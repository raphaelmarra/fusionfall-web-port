using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using OpenFusion.Unity25;
using UnityEditor;
using UnityEngine;
using Dict = System.Collections.Generic.Dictionary<string, object>;

// Spike 2026-11-19-clipes. Converte: ClipeDe (o do S5Tile.cs copiado) para cada clipe dos 6 arquivos e grava .asset.
// Audita (outra execução do Unity): relê do disco e chama AuditoriaHash.Compara("clipe", ...).
// Censo: só o leitor, em todos os bundles do índice; conta ligações duplicadas.
public static class SpikeClipes
{
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
    static string Saida => Environment.GetEnvironmentVariable("SPIKE_SAIDA") ?? "saida";
    static readonly string[] Arquivos = {
        "customassetbundle-ce09c4c9be8a046ca92e0044f22d1b99", "customassetbundle-755e8d758154e4b5cb1ee36c6cdedc63",
        "customassetbundle-9b69601ac51b441a3b641916ed45c1f0", "customassetbundle-903ddb08babc94bb1add9a53773d342e",
        "customassetbundle-bf22cf134e84044c18d80e6c70a99425", "customassetbundle-d44c8d83281084c7c860065e437b031e" };
    static readonly HashSet<string> Alvos = new HashSet<string> {
        "customassetbundle-ce09c4c9be8a046ca92e0044f22d1b99#34551", "customassetbundle-755e8d758154e4b5cb1ee36c6cdedc63#1733",
        "customassetbundle-9b69601ac51b441a3b641916ed45c1f0#208", "customassetbundle-903ddb08babc94bb1add9a53773d342e#181",
        "customassetbundle-903ddb08babc94bb1add9a53773d342e#205", "customassetbundle-bf22cf134e84044c18d80e6c70a99425#2286",
        "customassetbundle-d44c8d83281084c7c860065e437b031e#1181", "customassetbundle-d44c8d83281084c7c860065e437b031e#929" };

    static S5.Loja NovaLoja() => new S5.Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
    static Dict P(long pid) => new Dict { ["m_FileID"] = 0, ["m_PathID"] = pid };

    public static void Converte()
    {
        var loja = NovaLoja(); var mundo = new S5.Mundo(loja);
        var clipeDe = typeof(S5.Mundo).GetMethod("ClipeDe", BindingFlags.NonPublic | BindingFlags.Instance);
        string pasta = "Assets/" + Saida; if (!AssetDatabase.IsValidFolder(pasta)) AssetDatabase.CreateFolder("Assets", Saida);
        var sb = new StringBuilder();
        int n = 0;
        foreach (string arq in Arquivos)
        {
            var sf = loja.Arquivo(arq);
            foreach (var o in sf.Objects.Where(x => x.ClassId == 74))
            {
                var c = (AnimationClip)clipeDe.Invoke(mundo, new object[] { sf, P(o.PathId) });
                AssetDatabase.CreateAsset(c, $"{pasta}/{arq}_{o.PathId}.asset"); n++;
                string id = arq + "#" + o.PathId;
                if (!Alvos.Contains(id)) continue;
                // detalhe dos alvos: duplicatas por ligação, tempos, união e chaves depois do SetCurve
                var c25 = Clip25.From(loja.Le(sf, o));
                foreach (var g in ClipCurves.Build(c25, true).GroupBy(s => s.Path + "|" + s.Property).Where(g => g.Count() > 1))
                {
                    var ts = g.Select(s => s.T).ToList();
                    if (ts.All(t => t.SequenceEqual(ts[0]))) continue;
                    int uniao = ts.SelectMany(t => t).Distinct().Count();
                    var b = EditorCurveBinding.FloatCurve(g.First().Path, typeof(Transform), "m_" + char.ToUpperInvariant(g.First().Property[0]) + g.First().Property.Substring(1));
                    var ac = AnimationUtility.GetEditorCurve(c, b);
                    sb.AppendLine($"{id} {c25.Name} {g.Key}: {g.Count()} curvas, chaves [{string.Join(",", ts.Select(t => t.Length))}], união {uniao}, depois do SetCurve {ac?.keys.Length}");
                    sb.AppendLine("   tempos: " + string.Join(" | ", ts.Select(t => string.Join(" ", t.Select(x => x.ToString("R"))))));
                }
            }
        }
        AssetDatabase.SaveAssets();
        sb.AppendLine($"convertidos: {n}");
        Directory.CreateDirectory(Path.Combine(Raiz, Saida));
        File.WriteAllText(Path.Combine(Raiz, Saida, "converte.txt"), sb.ToString());
        EditorApplication.Exit(0);
    }

    public static void Audita()
    {
        var loja = NovaLoja();
        var compara = typeof(AuditoriaHash).GetMethod("Compara", BindingFlags.NonPublic | BindingFlags.Static);
        Func<UnityEngine.Object, string> ident = x => "";
        var sb = new StringBuilder(); int total = 0, iguais = 0;
        var div = new StringBuilder();
        foreach (string arq in Arquivos)
        {
            var sf = loja.Arquivo(arq);
            foreach (var o in sf.Objects.Where(x => x.ClassId == 74))
            {
                var conv = AssetDatabase.LoadAssetAtPath<AnimationClip>($"Assets/{Saida}/{arq}_{o.PathId}.asset");
                var (ho, hc, campo) = ((string, string, string))compara.Invoke(null, new object[] { "clipe", loja.Le(sf, o), conv, sf, loja, ident });
                total++; string id = arq + "#" + o.PathId;
                if (ho == hc) iguais++; else div.AppendLine($"{id}\t{campo}");
                if (Alvos.Contains(id)) sb.AppendLine($"alvo {id}: original {ho} convertido {hc} {(ho == hc ? "IGUAL" : "DIVERGE: " + campo)}");
            }
        }
        sb.AppendLine($"clipes {total}; iguais {iguais}; divergem {total - iguais}");
        sb.Append(div);
        File.WriteAllText(Path.Combine(Raiz, Saida, "audita.txt"), sb.ToString());
        EditorApplication.Exit(0);
    }

    // Censo só com o leitor: clipes (classe 74) de todos os bundles do índice.
    public static void Censo()
    {
        var bundles = File.ReadAllLines(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv")).Select(l => l.Split('\t')).Where(p => p.Length == 2).Select(p => p[1]).Distinct().ToList();
        var sb = new StringBuilder(); int clipes = 0, comDup = 0, comDupTempos = 0, erros = 0; double maiorDif = 0; string ondeMaior = ""; double maiorAng = 0, maiorPos = 0; string ondeAng = "", ondePos = "";
        var lista = new StringBuilder();
        var vistos = new HashSet<string>();
        foreach (string b in bundles)
        {
            UnityWebBundle wb;
            try { wb = UnityWebBundle.Parse(File.ReadAllBytes(Path.Combine(Raiz, "game-assets/beta-20100104", b))); } catch { erros++; continue; }
            foreach (var kv in wb.Files)
            {
                if (kv.Key.EndsWith(".dll") || !vistos.Add(kv.Key.ToLowerInvariant())) continue;
                SerializedFile sf; try { sf = SerializedFile.Parse(kv.Value); } catch { erros++; continue; }
                if (sf.Types.Count == 0) continue;
                foreach (var o in sf.Objects.Where(x => x.ClassId == 74))
                {
                    Clip25 c25; try { c25 = Clip25.From(sf.ReadObject(o, out _)); } catch { erros++; continue; }
                    clipes++;
                    var grupos = ClipCurves.Build(c25, true).GroupBy(s => s.Path + "|" + s.Property).Where(g => g.Count() > 1).ToList();
                    if (grupos.Count == 0) continue;
                    comDup++;
                    bool tempos = false;
                    foreach (var g in grupos)
                    {
                        var cs = g.ToList();
                        if (!cs.All(s => s.T.SequenceEqual(cs[0].T))) tempos = true;
                        // maior diferença de valor entre a última duplicata (a que fica) e as outras, nos tempos de todas
                        var ult = cs[cs.Count - 1];
                        foreach (var s in cs.Take(cs.Count - 1))
                            foreach (float t in s.T.Concat(ult.T))
                            {
                                double d = Math.Abs(ClipCurves.Eval(s, t) - ClipCurves.Eval(ult, t));
                                if (d > maiorDif) { maiorDif = d; ondeMaior = $"{kv.Key}#{o.PathId} {c25.Name} {g.Key} t={t}"; }
                            }
                    }
                    // rotação: ângulo entre os quatérnions (sinal não conta); posição e escala: maior diferença por componente
                    foreach (var g in grupos.Where(g => g.Key.EndsWith("|localRotation.x")))
                    {
                        string bas = g.Key.Substring(0, g.Key.Length - 1);
                        var comp = "xyzw".Select(ch => ClipCurves.Build(c25, true).Where(s => s.Path + "|" + s.Property == bas + ch).ToList()).ToArray();
                        var ult = comp.Select(l => l[l.Count - 1]).ToArray();
                        for (int j = 0; j < comp[0].Count - 1; j++)
                            foreach (float t in comp[0][j].T.Concat(ult[0].T))
                            {
                                double dot = 0, na = 0, nb = 0;
                                for (int k = 0; k < 4; k++) { double qa = ClipCurves.Eval(comp[k][j], t), qb = ClipCurves.Eval(ult[k], t); dot += qa * qb; na += qa * qa; nb += qb * qb; }
                                double ang = 2 * Math.Acos(Math.Min(1, Math.Abs(dot) / Math.Sqrt(na * nb))) * 180 / Math.PI;
                                if (ang > maiorAng) { maiorAng = ang; ondeAng = $"{kv.Key}#{o.PathId} {c25.Name} {bas} t={t}"; }
                            }
                    }
                    foreach (var g in grupos.Where(g => !g.Key.Contains("|localRotation.")))
                    {
                        var cs = g.ToList(); var ult = cs[cs.Count - 1];
                        foreach (var s in cs.Take(cs.Count - 1)) foreach (float t in s.T.Concat(ult.T))
                        { double d = Math.Abs(ClipCurves.Eval(s, t) - ClipCurves.Eval(ult, t)); if (d > maiorPos) { maiorPos = d; ondePos = $"{kv.Key}#{o.PathId} {c25.Name} {g.Key} t={t}"; } }
                    }
                    if (tempos) { comDupTempos++; lista.AppendLine($"{kv.Key.ToLowerInvariant()}#{o.PathId}\t{c25.Name}"); }
                }
            }
        }
        sb.AppendLine($"clipes lidos {clipes}; com ligação duplicada {comDup}; com duplicata de tempos diferentes {comDupTempos}; erros {erros}");
        sb.AppendLine($"maior diferença de valor entre duplicatas (última contra as outras): {maiorDif:R} em {ondeMaior}");
        sb.AppendLine($"maior ângulo entre a última rotação e a outra: {maiorAng:0.00} graus em {ondeAng}");
        sb.AppendLine($"maior diferença em posição ou escala: {maiorPos:R} em {ondePos}");
        sb.Append(lista);
        Directory.CreateDirectory(Path.Combine(Raiz, Saida));
        File.WriteAllText(Path.Combine(Raiz, Saida, "censo.txt"), sb.ToString());
        EditorApplication.Exit(0);
    }
}
