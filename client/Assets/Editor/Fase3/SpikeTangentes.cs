using System.IO;
using System.Linq;
using OpenFusion.Unity25;
using UnityEditor;
using UnityEngine;

// Spike (2026-11-18): EnsureQuaternionContinuity muda as tangentes das rotações? Mesmo clipe original, com e sem a chamada;
// conta as tangentes de entrada e saída diferentes das do leitor (ClipCurves.Build), curva a curva.
public static class SpikeTangentes
{
    public static void Roda()
    {
        var loja = new S5.Loja(Path.Combine(Application.dataPath, "../../derived/beta-20100104/indice-bundles.tsv"));
        var sb = new System.Text.StringBuilder();
        foreach (var (arq, pid) in new[] { ("customassetbundle-bd5f53480423447d7bcaed95cb2a96c8", 168L) })
        {
            var sf = loja.Arquivo(arq);
            var o = sf.Objects.First(x => x.PathId == pid);
            var c25 = Clip25.From(loja.Le(sf, o));
            foreach (bool garante in new[] { true, false })
            {
                var c = new AnimationClip { legacy = true };
                var curvas = ClipCurves.Build(c25, true);
                foreach (var sc in curvas)
                {
                    var keys = new Keyframe[sc.T.Length];
                    for (int k = 0; k < keys.Length; k++) keys[k] = new Keyframe(sc.T[k], sc.V[k], sc.In != null ? sc.In[k] : 0f, sc.Out != null ? sc.Out[k] : 0f);
                    c.SetCurve(sc.Path, typeof(Transform), sc.Property, new AnimationCurve(keys));
                }
                if (garante) c.EnsureQuaternionContinuity();
                int dif = 0, difSinal = 0, total = 0;
                foreach (var sc in curvas)
                {
                    var b = EditorCurveBinding.FloatCurve(sc.Path, typeof(Transform), "m_" + char.ToUpperInvariant(sc.Property[0]) + sc.Property.Substring(1));
                    var ac = AnimationUtility.GetEditorCurve(c, b);
                    if (ac == null) { sb.AppendLine($"sem curva: {sc.Path}|{sc.Property} (ligações: {string.Join(",", AnimationUtility.GetCurveBindings(c).Take(3).Select(x => x.propertyName))})"); continue; }
                    for (int k = 0; k < sc.T.Length; k++)
                    {
                        total++;
                        var kf = ac.keys[k];
                        bool igual = kf.inTangent == sc.In[k] && kf.outTangent == sc.Out[k] && kf.value == sc.V[k];
                        bool sinal = kf.inTangent == -sc.In[k] && kf.outTangent == -sc.Out[k] && kf.value == -sc.V[k];
                        if (!igual) { dif++; if (sinal) difSinal++; else if (dif - difSinal <= 3) sb.AppendLine($"  {sc.Path}|{sc.Property}[{k}] v {sc.V[k]:R}/{kf.value:R} in {sc.In[k]:R}/{kf.inTangent:R} out {sc.Out[k]:R}/{kf.outTangent:R}"); }
                    }
                }
                sb.AppendLine($"{arq}#{pid} EnsureQuaternionContinuity={garante}: chaves {total}; diferentes {dif}, das quais só sinal trocado {difSinal}");
            }
        }
        string saida = Path.Combine(Application.dataPath, "../../tests/bench/2026-11-18-spike-tangentes");
        Directory.CreateDirectory(saida);
        File.WriteAllText(Path.Combine(saida, "resultado.txt"), sb.ToString());
        EditorApplication.Exit(0);
    }
}
