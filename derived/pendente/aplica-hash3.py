"""P1b, rodada 3: hash real dos clipes de animação (curvas de Transform, eventos, modo de repetição, taxa de quadros).
Antes, o caso "clipe" do AuditoriaHash só comparava o tipo (portanto "2374 de 2374 iguais" não provava nada).
O sinal do quaternion é canônico por chave (q e -q são a mesma rotação; o Unity 6 exige continuidade de sinal, o 2.5 não).
Rodar com o Unity fechado, da raiz: python3 -I derived/pendente/aplica-hash3.py"""
import sys


def troca(p, a, b):
    s = open(p, encoding="utf-8").read()
    if s.count(a) != 1:
        sys.exit(f"{p}: esperava 1, achei {s.count(a)}: {a[:70]!r}")
    open(p, "w", encoding="utf-8").write(s.replace(a, b))


A = "client/Assets/Editor/Migracao/AuditoriaHash.cs"
troca(A, """            default:
                o.S("tipo", tipo); c.S("tipo", tipo);   // clipes: segunda etapa
                break;""",
"""            case "clipe":
            {
                var c25 = Clip25.From(d); var clip = (AnimationClip)conv;
                var co = new SortedDictionary<string, Curva>(StringComparer.Ordinal);
                foreach (ScalarCurve sc in ClipCurves.Build(c25, true))
                    co[sc.Path + "|" + NormalizaPropriedade(sc.Property)] = new Curva { T = sc.T, V = sc.V, In = sc.In ?? new float[sc.T.Length], Out = sc.Out ?? new float[sc.T.Length] };
                var cc = new SortedDictionary<string, Curva>(StringComparer.Ordinal);
                foreach (EditorCurveBinding b in AnimationUtility.GetCurveBindings(clip))
                {
                    if (b.type != typeof(Transform)) continue;
                    var ks = AnimationUtility.GetEditorCurve(clip, b).keys;
                    cc[b.path + "|" + NormalizaPropriedade(b.propertyName)] = new Curva { T = ks.Select(k => k.time).ToArray(), V = ks.Select(k => k.value).ToArray(), In = ks.Select(k => k.inTangent).ToArray(), Out = ks.Select(k => k.outTangent).ToArray() };
                }
                CanonicalizaQuaternions(co); CanonicalizaQuaternions(cc);
                foreach (var kv in co) { o.S("curva", kv.Key); o.F("t", kv.Value.T); o.F("v", kv.Value.V); o.F("i", kv.Value.In); o.F("o", kv.Value.Out); }
                foreach (var kv in cc) { c.S("curva", kv.Key); c.F("t", kv.Value.T); c.F("v", kv.Value.V); c.F("i", kv.Value.In); c.F("o", kv.Value.Out); }
                foreach (var e in c25.Events.OrderBy(x => x.Time).ThenBy(x => x.Func, StringComparer.Ordinal)) { o.S("evento", e.Func + "|" + (e.Data ?? "")); o.F("tempo", new[] { e.Time }); }
                foreach (var e in AnimationUtility.GetAnimationEvents(clip).OrderBy(x => x.time).ThenBy(x => x.functionName, StringComparer.Ordinal)) { c.S("evento", e.functionName + "|" + (e.stringParameter ?? "")); c.F("tempo", new[] { e.time }); }
                o.I("repeticao", c25.WrapMode); c.I("repeticao", (int)clip.wrapMode);
                o.F("taxa", new[] { c25.SampleRate }); c.F("taxa", new[] { clip.frameRate });
                o.I("curvas_de_material", c25.Floats.Count); c.I("curvas_de_material", AnimationUtility.GetCurveBindings(clip).Count(b => b.type != typeof(Transform)));
                break;
            }
            default:
                o.S("tipo", tipo); c.S("tipo", tipo);
                break;""")
troca(A, "    static string Nome(object chave) =>",
"""    sealed class Curva { public float[] T, V, In, Out; }

    static string NormalizaPropriedade(string p) => p.Replace("m_", "").ToLowerInvariant();

    // q e -q são a mesma rotação: por chave, o sinal que deixa positiva a maior componente (valores e tangentes juntos).
    static void CanonicalizaQuaternions(SortedDictionary<string, Curva> curvas)
    {
        foreach (var grupo in curvas.Keys.Where(k => k.Contains("|localrotation.")).GroupBy(k => k.Substring(0, k.IndexOf('|'))))
        {
            var comp = new Curva[4];
            string[] nomes = { "x", "y", "z", "w" };
            for (int i = 0; i < 4; i++) curvas.TryGetValue(grupo.Key + "|localrotation." + nomes[i], out comp[i]);
            if (comp.Any(x => x == null) || comp.Any(x => x.T.Length != comp[0].T.Length)) continue;
            for (int k = 0; k < comp[0].T.Length; k++)
            {
                int maior = 0;
                for (int i = 1; i < 4; i++) if (Mathf.Abs(comp[i].V[k]) > Mathf.Abs(comp[maior].V[k])) maior = i;
                if (comp[maior].V[k] >= 0) continue;
                for (int i = 0; i < 4; i++) { comp[i].V[k] = -comp[i].V[k]; comp[i].In[k] = -comp[i].In[k]; comp[i].Out[k] = -comp[i].Out[k]; }
            }
        }
    }

    static string Nome(object chave) =>""")

S5 = "client/Assets/Editor/S5/S5Tile.cs"
troca(S5, """            c.EnsureQuaternionContinuity();
            if (c25.Events.Count > 0)""",
"""            c.EnsureQuaternionContinuity();
            // modo de repetição e taxa de quadros do clipe original (o hash de conteúdo confere os dois)
            c.wrapMode = (WrapMode)c25.WrapMode;
            if (c25.SampleRate > 0f) c.frameRate = c25.SampleRate;
            if (c25.Events.Count > 0)""")
print("hash de clipes aplicado")
