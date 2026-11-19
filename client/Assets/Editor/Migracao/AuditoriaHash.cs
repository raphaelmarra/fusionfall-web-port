// Portão P1b (emenda E5 de docs/CONTRATO.md, decisão do RM: "o padrão de aceite é conteúdo bater byte a byte").
// Para cada asset convertido, o SHA-256 da representação canônica do conteúdo lido de volta do Unity é comparado
// com o do original decodificado. O mapa convertido → original é gravado pelo conversor (GravaMapa) no fim de
// cada fase de conversão: derived/hash/mapa-<fase>.tsv (tipo, arquivo original, pathId, guid, localFileId).
// Tipos: textura (formato, tamanho, mipmaps, filtro, repetição, bytes), malha (vértices, normais, UVs, cores,
// tangentes, pesos, bind poses, triângulos por submalha, caixa), som (bytes do Ogg), material (shader e cada
// propriedade do original). Clipes ficam para a segunda etapa (contagem, sem hash).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using OpenFusion.Unity25;
using UnityEditor;
using UnityEngine;
using Dict = System.Collections.Generic.Dictionary<string, object>;

public static class AuditoriaHash
{
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
    static string PastaMapa => Path.Combine(Raiz, "derived/hash");

    // ---------- mapa gravado pelo conversor ----------
    internal static void GravaMapa(S5.Loja loja, string fase)
    {
        Directory.CreateDirectory(PastaMapa);
        var sb = new StringBuilder();
        int naoSalvos = 0;
        foreach (var (tipo, sf, pid, obj) in S5.Mundo.Convertidos())
        {
            if (obj == null) continue;
            if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(obj, out string guid, out long lfid)) { naoSalvos++; continue; }
            sb.Append(tipo).Append('\t').Append(loja.NomeDe(sf)).Append('\t').Append(pid).Append('\t').Append(guid).Append('\t').Append(lfid).Append('\n');
        }
        File.WriteAllText(Path.Combine(PastaMapa, $"mapa-{fase}.tsv"), sb.ToString());
        File.WriteAllText(Path.Combine(PastaMapa, $"mapa-{fase}-nao-salvos.txt"), naoSalvos + "\n");
    }

    // ---------- auditoria ----------
    sealed class Linha { public string Tipo, Arquivo, Guid; public long Pid, Lfid; }

    internal static int Audita(string pasta)
    {
        var linhas = new List<Linha>();
        foreach (string f in Directory.Exists(PastaMapa) ? Directory.GetFiles(PastaMapa, "mapa-*.tsv") : new string[0])
            foreach (string l in File.ReadAllLines(f))
            {
                var p = l.Split('\t');
                if (p.Length == 5) linhas.Add(new Linha { Tipo = p[0], Arquivo = p[1], Pid = long.Parse(p[2]), Guid = p[3], Lfid = long.Parse(p[4]) });
            }
        // o mesmo original pode aparecer nos dois mapas (tiles e bundles): cada par original→convertido é conferido
        linhas = linhas.GroupBy(x => (x.Tipo, x.Arquivo, x.Pid, x.Guid, x.Lfid)).Select(g => g.First()).ToList();
        var loja = new S5.Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
        // identidade original de cada objeto convertido (para comparar referências de textura nos materiais)
        var porGuid = linhas.GroupBy(x => x.Guid).ToDictionary(g => g.Key, g => g.ToDictionary(x => x.Lfid, x => x.Arquivo + "#" + x.Pid));
        var assets = new Dictionary<string, Dictionary<long, UnityEngine.Object>>();
        Dictionary<long, UnityEngine.Object> DoArquivo(string guid)
        {
            if (assets.TryGetValue(guid, out var d)) return d;
            d = new Dictionary<long, UnityEngine.Object>();
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(guid)))
                if (o != null && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(o, out string _, out long lf)) d[lf] = o;
            if (assets.Count > 400) { assets.Clear(); EditorUtility.UnloadUnusedAssetsImmediate(); }
            return assets[guid] = d;
        }
        string Identidade(UnityEngine.Object o)
        {
            // nulo no original = textura padrão do shader no Unity 6 (não é asset do projeto)
            if (o == null || !AssetDatabase.Contains(o) || AssetDatabase.GetAssetPath(o).StartsWith("Resources/unity_builtin") || AssetDatabase.GetAssetPath(o).StartsWith("Library/")) return "nulo";
            return AssetDatabase.TryGetGUIDAndLocalFileIdentifier(o, out string g, out long lf) && porGuid.TryGetValue(g, out var m) && m.TryGetValue(lf, out string id) ? id : "fora-do-mapa:" + o.name;
        }

        var porTipo = new SortedDictionary<string, (int total, int iguais, int divergem, int ausentes)>();
        var exemplos = new StringBuilder("tipo\toriginal\tconvertido\tmotivo\n");
        int nEx = 0;
        foreach (var l in linhas)
        {
            porTipo.TryGetValue(l.Tipo, out var c); c.total++;
            string motivo = null;
            try
            {
                SerializedFile sf = loja.Arquivo(l.Arquivo);
                ObjectInfo oi = sf == null ? null : loja.Resolve(sf, new Dict { ["m_FileID"] = 0, ["m_PathID"] = l.Pid }).o;
                DoArquivo(l.Guid).TryGetValue(l.Lfid, out UnityEngine.Object conv);
                if (oi == null || conv == null) { c.ausentes++; motivo = oi == null ? "original não achado" : "convertido não achado"; }
                else
                {
                    Dict d = loja.Le(sf, oi);
                    var (ho, hc, campo) = Compara(l.Tipo, d, conv, sf, loja, Identidade);
                    if (ho == hc) c.iguais++; else { c.divergem++; motivo = campo; }
                }
            }
            catch (Exception e) { c.divergem++; motivo = "erro: " + e.GetType().Name + " " + e.Message; }
            porTipo[l.Tipo] = c;
            if (motivo != null && nEx++ < 3000) exemplos.Append(l.Tipo).Append('\t').Append(l.Arquivo).Append('#').Append(l.Pid).Append('\t').Append(AssetDatabase.GUIDToAssetPath(l.Guid)).Append('\t').Append(motivo).Append('\n');
        }
        int div = porTipo.Values.Sum(v => v.divergem + v.ausentes);
        var r = new StringBuilder($"Hash canônico (P1b): {linhas.Count} assets; veredito {(div == 0 ? "PASSOU" : "FALHOU")}; divergentes ou ausentes {div}\n");
        r.AppendLine("tipo\ttotal\tiguais\tdivergem\tausentes");
        foreach (var kv in porTipo) r.AppendLine($"{kv.Key}\t{kv.Value.total}\t{kv.Value.iguais}\t{kv.Value.divergem}\t{kv.Value.ausentes}");
        // motivo mais comum por tipo
        var motivos = exemplos.ToString().Split('\n').Skip(1).Where(x => x.Length > 0).Select(x => x.Split('\t')).GroupBy(x => x[0] + ": " + x[3].Split(' ')[0]).OrderByDescending(g => g.Count());
        r.AppendLine("\nmotivos (amostra até 3000):");
        foreach (var g in motivos.Take(30)) r.AppendLine($"  {g.Count()}\t{g.Key}");
        Directory.CreateDirectory(pasta);
        File.WriteAllText(Path.Combine(pasta, "hash-resumo.txt"), r.ToString());
        File.WriteAllText(Path.Combine(pasta, "hash-divergencias.tsv"), exemplos.ToString());
        Debug.Log("[hash] " + r);
        return div;
    }

    // Devolve (hash original, hash convertido, primeiro campo que diverge).
    static (string, string, string) Compara(string tipo, Dict d, UnityEngine.Object conv, SerializedFile sf, S5.Loja loja, Func<UnityEngine.Object, string> identidade)
    {
        var o = new Canon(); var c = new Canon();
        switch (tipo)
        {
            case "textura":
            {
                var t25 = Texture25.From(d); var t = (Texture2D)conv;
                if ((int)t.format != t25.Format && t.format == TextureFormat.RGBA32)
                {
                    // formato sem equivalente no Unity 6: conteúdo = pixels decodificados de cada nível original
                    var nv = S5.Mundo.NiveisDecodificados(t25);
                    o.I("niveis", nv.Count); c.I("niveis", t.mipmapCount);
                    for (int l = 0; l < nv.Count; l++) { o.B("pixels" + l, nv[l]); c.B("pixels" + l, l < t.mipmapCount ? t.GetPixelData<byte>(l).ToArray() : new byte[0]); }
                    o.I("largura", t25.Width); c.I("largura", t.width); o.I("altura", t25.Height); c.I("altura", t.height);
                    o.I("filtro", Mathf.Clamp(t25.FilterMode, 0, 2)); c.I("filtro", (int)t.filterMode);
                    o.I("repeticao", t25.WrapMode == 1 ? 1 : 0); c.I("repeticao", (int)t.wrapMode);
                    break;
                }
                o.I("formato", t25.Format); c.I("formato", (int)t.format);
                o.I("largura", t25.Width); c.I("largura", t.width);
                o.I("altura", t25.Height); c.I("altura", t.height);
                o.I("mipmaps", t25.MipMap ? 1 : 0); c.I("mipmaps", t.mipmapCount > 1 ? 1 : 0);
                o.I("filtro", Mathf.Clamp(t25.FilterMode, 0, 2)); c.I("filtro", (int)t.filterMode);
                o.I("repeticao", t25.WrapMode == 1 ? 1 : 0); c.I("repeticao", (int)t.wrapMode);
                o.B("bytes", t25.Data); c.B("bytes", t.isReadable ? t.GetRawTextureData() : Encoding.UTF8.GetBytes("ilegivel"));
                break;
            }
            case "malha":
            {
                var m25 = Mesh25.From(d); var m = (Mesh)conv;
                int n = m25.Positions.Length / 3;
                o.F("vertices", m25.Positions); c.F("vertices", m.vertices.SelectMany(v => new[] { v.x, v.y, v.z }).ToArray());
                o.F("normais", m25.Normals != null && m25.Normals.Length == n * 3 ? m25.Normals : new float[0]); c.F("normais", m.normals.SelectMany(v => new[] { v.x, v.y, v.z }).ToArray());
                o.F("uv", m25.UV != null && m25.UV.Length == n * 2 ? m25.UV : new float[0]); c.F("uv", m.uv.SelectMany(v => new[] { v.x, v.y }).ToArray());
                o.F("uv1", m25.UV1 != null && m25.UV1.Length == n * 2 ? m25.UV1 : new float[0]); c.F("uv1", m.uv2.SelectMany(v => new[] { v.x, v.y }).ToArray());
                o.F("tangentes", m25.Tangents != null && m25.Tangents.Length == n * 4 ? m25.Tangents : new float[0]); c.F("tangentes", m.tangents.SelectMany(v => new[] { v.x, v.y, v.z, v.w }).ToArray());
                o.B("cores", m25.Colors ?? new byte[0]); c.B("cores", m.colors32.SelectMany(k => new[] { k.r, k.g, k.b, k.a }).ToArray());
                bool comPele = m25.BoneIdx != null && m25.BoneIdx.Length == n * 4;
                o.I("ossos", comPele ? m25.BoneIdx.Length : 0); c.I("ossos", m.boneWeights.Length * 4);
                if (comPele && m.boneWeights.Length == n)
                {
                    o.I("idx", 0); o.F("pesos", m25.BoneW); foreach (int b in m25.BoneIdx) o.I("i", b);
                    c.I("idx", 0); c.F("pesos", m.boneWeights.SelectMany(w => new[] { w.weight0, w.weight1, w.weight2, w.weight3 }).ToArray());
                    foreach (var w in m.boneWeights) { c.I("i", w.boneIndex0); c.I("i", w.boneIndex1); c.I("i", w.boneIndex2); c.I("i", w.boneIndex3); }
                }
                o.F("bindposes", (m25.BindPose ?? new float[0][]).SelectMany(f => f).ToArray());
                c.F("bindposes", m.bindposes.SelectMany(mx => Enumerable.Range(0, 16).Select(k => mx[k / 4, k % 4])).ToArray());
                o.I("submalhas", m25.SubmeshTriangles.Length); c.I("submalhas", m.subMeshCount);
                for (int s = 0; s < m25.SubmeshTriangles.Length; s++) o.Is("tri" + s, m25.SubmeshTriangles[s]);
                for (int s = 0; s < m.subMeshCount; s++) c.Is("tri" + s, m.GetTriangles(s));
                o.F("caixa", m25.AabbCenter.Concat(m25.AabbExtent).ToArray()); c.F("caixa", new[] { m.bounds.center.x, m.bounds.center.y, m.bounds.center.z, m.bounds.extents.x, m.bounds.extents.y, m.bounds.extents.z });
                break;
            }
            case "som":
            {
                o.B("ogg", d["audio data"] as byte[] ?? new byte[0]);
                string p = AssetDatabase.GetAssetPath(conv);
                c.B("ogg", File.Exists(p) ? File.ReadAllBytes(p) : new byte[0]);
                break;
            }
            case "material":
            {
                var mat = (Material)conv;
                // o shader é comparado pelo que o Unity resolve (o 6 aceita nomes antigos como apelido)
                string so = S5.Mundo.NomeNoUnity6(NomeDoShader(d, sf, loja));
                o.S("shader", Shader.Find(so) ? Shader.Find(so).name : so); c.S("shader", mat.shader ? mat.shader.name : "nulo");
                var sp = (Dict)d["m_SavedProperties"];
                // conteúdo do material = propriedades que o shader declara; sobra de shader antigo do 2.5 não conta
                var declaradas = new HashSet<string>();
                if (mat.shader) for (int i = 0; i < mat.shader.GetPropertyCount(); i++) declaradas.Add(mat.shader.GetPropertyName(i));
                bool Usa(object x) => declaradas.Contains(Nome(((Dict)x)["first"]));
                foreach (object it in ((object[])sp["m_TexEnvs"]).Where(Usa).OrderBy(x => Nome(((Dict)x)["first"]), StringComparer.Ordinal))
                {
                    var par = (Dict)it; string nome = Nome(par["first"]); var te = (Dict)par["second"];
                    var (tsf, to) = loja.Resolve(sf, te["m_Texture"]);
                    o.S(nome, to == null ? "nulo" : loja.NomeDe(tsf) + "#" + to.PathId);
                    bool tem = mat.GetTexturePropertyNames().Contains(nome);
                    c.S(nome, tem ? identidade(mat.GetTexture(nome)) : "propriedade ausente");
                    var es = (Dict)te["m_Scale"]; var of = (Dict)te["m_Offset"];
                    o.F(nome + ".st", new[] { (float)es["x"], (float)es["y"], (float)of["x"], (float)of["y"] });
                    var cs = tem ? mat.GetTextureScale(nome) : Vector2.zero; var co = tem ? mat.GetTextureOffset(nome) : Vector2.zero;
                    c.F(nome + ".st", new[] { cs.x, cs.y, co.x, co.y });
                    // rotação do 2.5: sem rotação o pivô não tem efeito e fica fora da conta; com rotação, ângulo e pivô
                    float ro = te.TryGetValue("m_Rotation", out object rr) ? Convert.ToSingle(rr) : 0f; var pv = (Dict)te["m_Pivot"];
                    o.F(nome + ".rot", ro == 0f ? new[] { 0f, 0f, 0f } : new[] { ro, Convert.ToSingle(pv["x"]), Convert.ToSingle(pv["y"]) });
                    float rc = mat.HasProperty(nome + "_Rot") ? mat.GetFloat(nome + "_Rot") : 0f;
                    var vc = mat.HasProperty(nome + "_Pivot") ? mat.GetVector(nome + "_Pivot") : Vector4.zero;
                    c.F(nome + ".rot", rc == 0f ? new[] { 0f, 0f, 0f } : new[] { rc, vc.x, vc.y });
                }
                foreach (object it in ((object[])sp["m_Floats"]).Where(Usa).OrderBy(x => Nome(((Dict)x)["first"]), StringComparer.Ordinal))
                {
                    var par = (Dict)it; string nome = Nome(par["first"]);
                    o.F(nome, new[] { Convert.ToSingle(par["second"]) }); c.F(nome, new[] { mat.GetFloat(nome) });
                }
                foreach (object it in ((object[])sp["m_Colors"]).Where(Usa).OrderBy(x => Nome(((Dict)x)["first"]), StringComparer.Ordinal))
                {
                    var par = (Dict)it; string nome = Nome(par["first"]); var k = (Dict)par["second"];
                    o.F(nome, new[] { (float)k["r"], (float)k["g"], (float)k["b"], (float)k["a"] });
                    var cc = mat.GetColor(nome);
                    c.F(nome, new[] { cc.r, cc.g, cc.b, cc.a });
                }
                break;
            }
            case "rendertextura":
            {
                var rt = (RenderTexture)conv;
                o.I("largura", Convert.ToInt32(d["m_Width"])); c.I("largura", rt.width);
                o.I("altura", Convert.ToInt32(d["m_Height"])); c.I("altura", rt.height);
                break;
            }
            case "clipe":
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
                // curvas de material: cada curva do original pelo nome traduzido; sem equivalente entra com o nome original e diverge
                var mo = new SortedDictionary<string, Curva>(StringComparer.Ordinal);
                foreach (var f in c25.Floats.Where(f => f.T != null && f.T.Length > 0))
                {
                    string chave = (f.Path ?? "") + "|" + (S5.Mundo.PropriedadeDeMaterial(f.Attribute) ?? "sem equivalente " + f.Attribute);
                    var nova = new Curva { T = f.T, V = f.V, In = f.In ?? new float[f.T.Length], Out = f.Out ?? new float[f.T.Length] };
                    // "[n]._X" de vários índices cai numa ligação só: colapsa se as curvas são iguais; se não, diverge de propósito
                    if (mo.TryGetValue(chave, out Curva ja)) { if (!Igual(ja, nova)) mo[chave + "|índice divergente " + f.Attribute] = nova; continue; }
                    mo[chave] = nova;
                }
                var mc = new SortedDictionary<string, Curva>(StringComparer.Ordinal);
                foreach (EditorCurveBinding b in AnimationUtility.GetCurveBindings(clip).Where(b => b.type != typeof(Transform)))
                {
                    var ks = AnimationUtility.GetEditorCurve(clip, b).keys;
                    mc[b.path + "|" + b.propertyName] = new Curva { T = ks.Select(k => k.time).ToArray(), V = ks.Select(k => k.value).ToArray(), In = ks.Select(k => k.inTangent).ToArray(), Out = ks.Select(k => k.outTangent).ToArray() };
                }
                o.I("curvas_de_material", mo.Count); c.I("curvas_de_material", mc.Count);
                foreach (var kv in mo) { o.S("curva", kv.Key); o.F("t", kv.Value.T); o.F("v", kv.Value.V); o.F("i", kv.Value.In); o.F("o", kv.Value.Out); }
                foreach (var kv in mc) { c.S("curva", kv.Key); c.F("t", kv.Value.T); c.F("v", kv.Value.V); c.F("i", kv.Value.In); c.F("o", kv.Value.Out); }
                break;
            }
            default:
                o.S("tipo", tipo); c.S("tipo", tipo);
                break;
        }
        return (o.Hash(), c.Hash(), Canon.PrimeiraDiferenca(o, c));
    }

    sealed class Curva { public float[] T, V, In, Out; }

    static bool Igual(Curva a, Curva b) => a.T.SequenceEqual(b.T) && a.V.SequenceEqual(b.V) && a.In.SequenceEqual(b.In) && a.Out.SequenceEqual(b.Out);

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

    static string Nome(object chave) => chave as string ?? (chave is Dict cd && cd.TryGetValue("name", out object nn) ? nn as string : "?");

    static string NomeDoShader(Dict d, SerializedFile sf, S5.Loja loja)
    {
        var (ssf, so) = loja.Resolve(sf, d["m_Shader"]);
        if (so == null) return S5.Mundo.NomeInterno(sf, d["m_Shader"]) ?? "nulo";
        Dict s = loja.Le(ssf, so);
        string texto = s.TryGetValue("m_Script", out object sc) ? sc as string : null;
        var m = texto == null ? null : System.Text.RegularExpressions.Regex.Match(texto, "Shader\\s+\"([^\"]+)\"");
        return m != null && m.Success ? m.Groups[1].Value : (s.TryGetValue("m_Name", out object nm) ? nm as string : "?");
    }

    // Representação canônica: campos em ordem, cada um com nome e bytes; o hash é o SHA-256 da concatenação.
    sealed class Canon
    {
        readonly List<(string nome, byte[] bytes)> campos = new List<(string, byte[])>();
        public void I(string n, int v) => campos.Add((n, BitConverter.GetBytes(v)));
        public void S(string n, string v) => campos.Add((n, Encoding.UTF8.GetBytes(v ?? "nulo")));
        public void B(string n, byte[] v) => campos.Add((n, v ?? new byte[0]));
        public void F(string n, float[] v) { var b = new byte[v.Length * 4]; Buffer.BlockCopy(v, 0, b, 0, b.Length); campos.Add((n, b)); }
        public void Is(string n, int[] v) { var b = new byte[v.Length * 4]; Buffer.BlockCopy(v, 0, b, 0, b.Length); campos.Add((n, b)); }
        public string Hash()
        {
            using var sha = SHA256.Create();
            using var ms = new MemoryStream();
            foreach (var (n, b) in campos) { var nb = Encoding.UTF8.GetBytes(n); ms.Write(nb, 0, nb.Length); ms.Write(BitConverter.GetBytes(b.Length), 0, 4); ms.Write(b, 0, b.Length); }
            return Convert.ToBase64String(sha.ComputeHash(ms.ToArray()));
        }
        public static string PrimeiraDiferenca(Canon a, Canon b)
        {
            for (int i = 0; i < Math.Max(a.campos.Count, b.campos.Count); i++)
            {
                if (i >= a.campos.Count || i >= b.campos.Count) return "campos a mais ou a menos";
                if (a.campos[i].nome != b.campos[i].nome) return "ordem dos campos: " + a.campos[i].nome;
                if (!a.campos[i].bytes.SequenceEqual(b.campos[i].bytes))
                {
                    // contexto: o último campo de texto antes deste (por exemplo, o nome da curva) e o primeiro float diferente
                    string ctx = "";
                    for (int j = i - 1; j >= 0; j--) if (a.campos[j].nome == "curva") { ctx = " em " + Encoding.UTF8.GetString(a.campos[j].bytes); break; }
                    byte[] x = a.campos[i].bytes, y = b.campos[i].bytes;
                    if (x.Length == y.Length && x.Length % 4 == 0)
                        for (int k = 0; k < x.Length; k += 4)
                            if (BitConverter.ToInt32(x, k) != BitConverter.ToInt32(y, k))
                            { ctx += $"; índice {k / 4}: {BitConverter.ToSingle(x, k):R} no original, {BitConverter.ToSingle(y, k):R} no convertido"; break; }
                    return $"{a.campos[i].nome} ({x.Length} bytes no original, {y.Length} no convertido){ctx}";
                }
            }
            return "igual";
        }
    }
}
