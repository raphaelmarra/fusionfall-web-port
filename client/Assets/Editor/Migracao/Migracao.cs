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
    static readonly string[] Ordem = { "tiles", "bundles", "auditoria", "amostra", "build" };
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
                    return sem == 0 ? "ok" : $"FALHOU: {sem} caminhos sem asset";
                }
            case "auditoria":
                {
                    int d = AuditoriaConservacao.Audita(pasta);
                    return d == 0 ? "ok" : $"FALHOU: divergência total {d} (auditoria-resumo.txt)";
                }
            case "amostra":
                {
                    int d = ValidaAmostra.ValidaEm(pasta);
                    return d == 0 ? "ok" : d < 0 ? "FALHOU: exceção no validador (amostra.txt)" : $"FALHOU: {d} amostras divergentes (amostra.txt)";
                }
            case "build":
                ConversorDeBundles.rel.Clear();
                ConversorDeBundles.Compila();
                File.WriteAllText(Path.Combine(pasta, "conversao-build.txt"), ConversorDeBundles.rel.ToString());
                return "ok";
        }
        throw new ArgumentException("fase desconhecida: " + fase);
    }
}
