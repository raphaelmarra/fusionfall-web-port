// Comando único da migração (pacote U01 de docs/CONTRATO.md). Chamado por scripts/migrar.sh.
// Fases, nesta ordem: tiles → bundles → auditoria → amostra → build. FF_FASES escolhe quais rodam.
// Portão P1: divergência na auditoria, caminho sem asset ou amostra divergente falham a rodada e pulam o build.
// Variáveis: FF_RODADA (pasta do relatório), FF_FASES, FF_SAIDA (build de trabalho), FF_BUNDLES e FF_TILES (perfil).
// Saída: 0 passou; 1 portão falhou; 2 erro de execução.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class Migracao
{
    static readonly string[] Ordem = { "tiles", "bundles", "shaders", "auditoria", "hash", "cena", "amostra", "build" };
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));

    public static void Rodada()
    {
        int codigo = 0;
        bool bloqueado = false;
        string pasta = Environment.GetEnvironmentVariable("FF_RODADA");
        if (string.IsNullOrEmpty(pasta)) pasta = Path.Combine("tests/bench", DateTime.Now.ToString("yyyy-MM-dd") + "-rodada-" + DateTime.Now.ToString("HHmm"));
        if (!Path.IsPathRooted(pasta)) pasta = Path.Combine(Raiz, pasta);
        Directory.CreateDirectory(pasta);
        var tsv = new StringBuilder("fase\tsegundos\tresultado\n");
        void Grava() => File.WriteAllText(Path.Combine(pasta, "fases.tsv"), tsv.ToString());

        var pedidas = (Environment.GetEnvironmentVariable("FF_FASES") ?? string.Join(",", Ordem)).Split(',').Select(f => f.Trim()).Where(f => f != "").ToList();
        var desconhecidas = pedidas.Except(Ordem).ToList();
        if (desconhecidas.Count > 0)
        {
            tsv.Append($"-\t0\tERRO: fase desconhecida: {string.Join(", ", desconhecidas)}\n"); Grava();
            EditorApplication.Exit(2); return;
        }
        string saida = Environment.GetEnvironmentVariable("FF_SAIDA");
        ConversorDeBundles.Saida = string.IsNullOrEmpty(saida) ? Path.Combine(Raiz, "derived/webgl-trabalho") : (Path.IsPathRooted(saida) ? saida : Path.Combine(Raiz, saida));
        ConversorDeBundles.Relatorio = pasta;
        ConverteMundo.RelatorioInicio = pasta;

        foreach (string fase in Ordem.Where(pedidas.Contains))
        {
            if (bloqueado && fase == "build") { tsv.Append("build\t0\tpulada: portão P1 falhou\n"); Grava(); continue; }
            var t0 = DateTime.Now;
            string resultado;
            try
            {
                resultado = Executa(fase, pasta);
                if (resultado != "ok") bloqueado = true;
            }
            catch (Exception e)
            {
                resultado = $"ERRO: {e.GetType().Name}: {e.Message}";
                File.AppendAllText(Path.Combine(pasta, "erro.txt"), $"[{fase}] {e}\n");
                Debug.LogError($"[migracao] {fase}: {e}");
                codigo = 2; bloqueado = true;
            }
            tsv.Append($"{fase}\t{(DateTime.Now - t0).TotalSeconds:0}\t{resultado}\n");
            Grava();
            Debug.Log($"[migracao] {fase}: {resultado}");
            if (codigo == 2) break;
        }
        if (codigo == 0 && bloqueado) codigo = 1;
        EditorApplication.Exit(codigo);
    }

    // Devolve "ok" ou a falha do portão; lança exceção em erro de execução.
    static string Executa(string fase, string pasta)
    {
        switch (fase)
        {
            case "tiles":
                // Regra 2 do contrato: nenhuma conversão parcial antes do U02 provar idempotência.
                if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("S5_TILES")))
                    throw new InvalidOperationException("S5_TILES definido: conversão parcial de tiles proibida (CONTRATO, regra 2)");
                ConverteMundo.ConverteTiles(ConverteMundo.Tiles(), pasta);
                return "ok";
            case "bundles":
                {
                    ConversorDeBundles.rel.Clear();
                    var entradas = ConversorDeBundles.Converte();
                    ConverteMundo.MontaInicio();
                    ConversorDeBundles.GeraBundles(entradas);
                    ConversorDeBundles.ConfereValores();
                    File.WriteAllText(Path.Combine(pasta, "conversao-bundles.txt"), ConversorDeBundles.rel.ToString());
                    int fora = entradas.Count(e => e.Falha != null && e.Falha.StartsWith("fora do passo"));
                    int sem = entradas.Count(e => e.Falha != null || e.Arquivo == null) - fora;
                    if (ConversorDeBundles.DependenciasForaDoOriginal > 0) return $"FALHOU: {ConversorDeBundles.DependenciasForaDoOriginal} dependências entre resourceFiles que o original não tinha (conversao-bundles.txt)";
                    return sem == 0 ? "ok" : $"FALHOU: {sem} caminhos sem asset";
                }
            case "shaders":
                // Fase incremental (2026-11-19): só refaz bundles mudados (em geral o "shaders"), sem converter de novo.
                ConversorDeBundles.rel.Clear();
                ConversorDeBundles.GeraBundlesIncremental();
                File.WriteAllText(Path.Combine(pasta, "conversao-shaders.txt"), ConversorDeBundles.rel.ToString());
                return ConversorDeBundles.DependenciasForaDoOriginal > 0 ? $"FALHOU: {ConversorDeBundles.DependenciasForaDoOriginal} dependências fora do original" : "ok";
            case "auditoria":
                {
                    int d = AuditoriaConservacao.Audita(pasta);
                    return d == 0 ? "ok" : $"FALHOU: divergência total {d} (auditoria-resumo.txt)";
                }
            case "hash":
                {
                    int d = AuditoriaHash.Audita(pasta);
                    return d == 0 ? "ok" : $"FALHOU (P1b): {d} assets com conteúdo diferente do original (hash-resumo.txt)";
                }
            case "cena":
                {
                    int dv = AuditoriaCena.Audita(pasta);
                    return dv == 0 ? "ok" : $"FALHOU (P1b, cena): {dv} registros diferentes do original (cena-resumo.txt)";
                }
            case "amostra":
                {
                    int d = ValidaAmostra.ValidaEm(pasta);
                    return d == 0 ? "ok" : d < 0 ? "FALHOU: exceção no validador (amostra.txt)" : $"FALHOU: {d} amostras divergentes (amostra.txt)";
                }
            case "build":
                {
                    string p2 = IncluiShadersPedidos(pasta);
                    if (p2 != "ok") return p2;
                }
                ConversorDeBundles.rel.Clear();
                ConversorDeBundles.Compila();
                File.WriteAllText(Path.Combine(pasta, "conversao-build.txt"), ConversorDeBundles.rel.ToString());
                return "ok";
        }
        throw new ArgumentException("fase desconhecida: " + fase);
    }

    // U07 (portão P2): todo shader que o código pede por nome (Shader.Find("...")) entra na lista
    // "sempre incluído"; sem isso o build não leva o shader e o Find devolve nulo no navegador.
    // Os shaders de terreno do 2.x (Hidden/TerrainEngine/...) são pendência conhecida do U13 (A14).
    static string IncluiShadersPedidos(string pasta)
    {
        var nomes = new SortedSet<string>(StringComparer.Ordinal);
        // lista fechada: todo shader que o jogo original podia pedir por nome (ScriptMapper do mainData)
        var lojaSm = new S5.Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
        var md = lojaSm.Arquivo("maindata");
        var sm = md?.Objects.FirstOrDefault(x => x.ClassId == 94);
        if (sm != null && lojaSm.Le(md, sm)["m_Shaders"] is Dictionary<string, object> mapa && mapa["m_ObjectToName"] is object[] pares)
            foreach (object par in pares) nomes.Add(((Dictionary<string, object>)par)["second"] as string);
        foreach (string dir in new[] { "Scripts", "Plugins/FusionFall" })
            foreach (string f in Directory.GetFiles(Path.Combine(Application.dataPath, dir), "*.cs", SearchOption.AllDirectories))
                foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(f), "Shader\\.Find\\(\"([^\"]+)\"\\)"))
                    nomes.Add(m.Groups[1].Value);
        UnityEngine.Object gs = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0];
        var so = new SerializedObject(gs);
        SerializedProperty lista = so.FindProperty("m_AlwaysIncludedShaders");
        // Recurso interno do editor ("Library/unity default resources") não pode ir para o build.
        bool DoEditor(UnityEngine.Object o) => AssetDatabase.GetAssetPath(o) == "Library/unity default resources";
        for (int i = lista.arraySize - 1; i >= 0; i--)
        {
            var o = lista.GetArrayElementAtIndex(i).objectReferenceValue;
            if (o != null && DoEditor(o)) { lista.GetArrayElementAtIndex(i).objectReferenceValue = null; lista.DeleteArrayElementAtIndex(i); }
        }
        var ja = new HashSet<Shader>();
        for (int i = 0; i < lista.arraySize; i++) if (lista.GetArrayElementAtIndex(i).objectReferenceValue is Shader s0) ja.Add(s0);
        var faltam = new List<string>();
        int incluidos = 0;
        foreach (string n in nomes)
        {
            Shader s = Shader.Find(n) ?? Shader.Find(S5.Mundo.NomeNoUnity6(n));
            if (s == null) { faltam.Add(n); continue; }
            if (DoEditor(s)) continue;   // shader interno do motor: o player já tem o próprio
            if (!ja.Add(s)) continue;
            lista.InsertArrayElementAtIndex(lista.arraySize);
            lista.GetArrayElementAtIndex(lista.arraySize - 1).objectReferenceValue = s;
            incluidos++;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        // Só bloqueia o que existia no original: nome que o código pede e o jogo de 2010 não tinha
        // (ex.: SkinnedToonShading_vertexColorAD) também devolvia nulo no original.
        var doOriginal = new HashSet<string>();
        string pastaOrig = Path.Combine(Raiz, "derived/shaders/originais");
        if (Directory.Exists(pastaOrig))
            foreach (string f in Directory.GetFiles(pastaOrig, "*.shader"))
            {
                var m0 = System.Text.RegularExpressions.Regex.Match(File.ReadAllText(f), "Shader\\s+\"([^\"]+)\"");
                if (m0.Success) doOriginal.Add(m0.Groups[1].Value);
            }
        var bloqueiam = faltam.Where(n => !n.StartsWith("Hidden/TerrainEngine/") && doOriginal.Contains(n)).ToList();
        File.WriteAllText(Path.Combine(pasta, "shaders-pedidos.txt"),
            $"pedidos por nome: {nomes.Count}; incluídos nesta rodada: {incluidos}; sem shader no projeto: {faltam.Count}\n" +
            string.Join("\n", faltam.Select(n => "  " + n + (bloqueiam.Contains(n) ? "" : doOriginal.Contains(n) ? "  (pendência do U13)" : "  (não existe no original)"))) + "\n");
        return bloqueiam.Count == 0 ? "ok" : "FALHOU (P2): shader pedido por nome sem shader no projeto: " + string.Join(", ", bloqueiam);
    }
}
