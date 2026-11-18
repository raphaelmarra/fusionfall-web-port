// Validador por amostragem do motor de conversão (pedido do RM: "cria um código, executa e valida
// aleatoriamente se deu certo"). Sorteia caminhos originais com semente fixa e compara o arquivo
// convertido com o objeto original, lido pelo mesmo leitor do Unity 2.5 provado no S5.
//   Unity -batchmode -projectPath client -executeMethod ValidaAmostra.Roda -quit
// Variáveis: FF_AMOSTRA (por classe, padrão 30), FF_SEMENTE (padrão 1), FF_BUNDLES (como no motor).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using OpenFusion.Unity25;
using UnityEditor;
using UnityEngine;
using Dict = System.Collections.Generic.Dictionary<string, object>;

public static class ValidaAmostra
{
    const string Pasta = "Assets/Convertido/PorCaminho";
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
    static readonly StringBuilder rel = new StringBuilder();
    static void R(string s) { rel.AppendLine(s); Debug.Log("[amostra] " + s); }

    public static void Roda()
    {
        int codigo = 0;
        try { Valida(); }
        catch (Exception e) { R("FALHOU: " + e); codigo = 1; }
        string pasta = Path.Combine(Raiz, "tests/bench/2026-11-16-f1-4a-tutorial");
        Directory.CreateDirectory(pasta);
        File.WriteAllText(Path.Combine(pasta, "amostra.txt"), rel.ToString());
        EditorApplication.Exit(codigo);
    }

    // Comando único: grava amostra.txt na pasta da rodada e devolve quantas amostras divergem.
    internal static int ValidaEm(string pasta)
    {
        rel.Clear();
        int divergentes;
        try { divergentes = Valida(); }
        catch (Exception e) { R("FALHOU: " + e); divergentes = -1; }
        Directory.CreateDirectory(pasta);
        File.WriteAllText(Path.Combine(pasta, "amostra.txt"), rel.ToString());
        return divergentes;
    }

    static string ArquivoDe(string bundle, string caminho, string ext)
    {
        string limpo = new string(caminho.Select(c => char.IsLetterOrDigit(c) || " _-./".IndexOf(c) >= 0 ? c : '_').ToArray());
        return $"{Pasta}/{bundle}/{limpo}{ext}";
    }

    static int Valida()
    {
        int n = int.TryParse(Environment.GetEnvironmentVariable("FF_AMOSTRA"), out int a) ? a : 30;
        int semente = int.TryParse(Environment.GetEnvironmentVariable("FF_SEMENTE"), out int s) ? s : 1;
        string env = Environment.GetEnvironmentVariable("FF_BUNDLES");
        string[] bundles = string.IsNullOrEmpty(env)
            ? Directory.GetDirectories(Path.Combine(Raiz, "client", Pasta)).Select(Path.GetFileName).Where(d => d != "rec").ToArray()
            : env.Split(',').Select(b => b.Trim()).ToArray();
        string tsv = Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv");
        var internos = File.ReadAllLines(tsv).Select(l => l.Split('\t')).Where(p => p.Length == 2)
            .GroupBy(p => p[1]).ToDictionary(g => g.Key, g => g.Select(p => p[0]).ToList());
        var loja = new S5.Loja(tsv);

        // Índice de todos os caminhos dos bundles, por classe do objeto original
        var porClasse = new Dictionary<int, List<(string bundle, string caminho, SerializedFile sf, ObjectInfo o)>>();
        foreach (string b in bundles)
            foreach (string interno in internos.TryGetValue(b, out var l) ? l : new List<string>())
            {
                SerializedFile sf = loja.Arquivo(interno);
                if (sf == null) continue;
                foreach (ObjectInfo ab in loja.Objetos(sf).Where(o => o.ClassId == 142))
                    foreach (object item in (object[])loja.Le(sf, ab)["m_Container"])
                    {
                        var par = (Dict)item;
                        var (tsf, to) = loja.Resolve(sf, ((Dict)par["second"])["asset"]);
                        if (to == null) continue;
                        if (!porClasse.TryGetValue(to.ClassId, out var lista)) porClasse[to.ClassId] = lista = new List<(string, string, SerializedFile, ObjectInfo)>();
                        lista.Add((b, (string)par["first"], tsf, to));
                    }
            }
        R($"amostra de até {n} por classe, semente {semente}, bundles: {string.Join(", ", bundles)}");

        var rnd = new System.Random(semente);
        int total = 0, ok = 0;
        foreach (var kv in porClasse.OrderBy(k => k.Key))
        {
            var sorteio = kv.Value.OrderBy(_ => rnd.Next()).Take(n).ToList();
            int okClasse = 0, testados = 0;
            foreach (var (b, caminho, sf, o) in sorteio)
            {
                string resultado;
                try { resultado = Compara(kv.Key, b, caminho, sf, o, loja); }
                catch (Exception e) { resultado = "ERRO " + e.GetType().Name + ": " + e.Message; }
                if (resultado == null) continue;   // classe sem comparação definida
                testados++;
                if (resultado == "ok") okClasse++;
                else R($"  DIVERGE classe {kv.Key} {b} {caminho}: {resultado}");
            }
            if (testados > 0) R($"classe {kv.Key}: {okClasse} de {testados} iguais ao original (de {kv.Value.Count} caminhos)");
            else R($"classe {kv.Key}: sem comparação definida ({kv.Value.Count} caminhos)");
            total += testados; ok += okClasse;
        }
        R($"RESULTADO: {ok} de {total} amostras iguais ao original");
        return total - ok;
    }

    // Devolve "ok", a divergência em texto, ou null quando a classe não tem comparação definida.
    static string Compara(int classe, string bundle, string caminho, SerializedFile sf, ObjectInfo o, S5.Loja loja)
    {
        Dict d = loja.Le(sf, o);
        switch (classe)
        {
            case 28:   // textura: pixels decodificados do original contra o PNG gravado
            {
                Texture25 t25 = Texture25.From(d);
                var ta = AssetDatabase.LoadAssetAtPath<Texture2D>(ConversorDeBundles.ArquivoDaTextura(bundle, caminho, t25.Name));
                if (ta == null) return "textura ausente";
                if (ta.width != t25.Width || ta.height != t25.Height) return $"tamanho {ta.width}x{ta.height} contra {t25.Width}x{t25.Height}";
                // formato sem equivalente no Unity 6: compara os pixels decodificados do nível 0 (regra do P1b)
                if ((int)ta.format != t25.Format)
                    return ta.format == TextureFormat.RGBA32 && ta.GetPixelData<byte>(0).ToArray().SequenceEqual(S5.Mundo.NiveisDecodificados(t25)[0]) ? "ok" : $"formato {ta.format} contra {t25.Format}";
                return ta.GetRawTextureData().SequenceEqual(t25.Data) ? "ok" : "bytes diferentes";
                string arq = "";
                byte[] orig = t25.ToRGBA32();
                var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                t.LoadImage(File.ReadAllBytes(arq));
                try
                {
                    if (t.width != t25.Width || t.height != t25.Height) return $"tamanho {t.width}x{t.height} contra {t25.Width}x{t25.Height}";
                    // GetPixels32 não depende do formato que o LoadImage escolhe (RGBA32 ou ARGB32)
                    Color32[] conv = t.GetPixels32();
                    if (conv.Length * 4 != orig.Length) return $"{conv.Length} pixels contra {orig.Length / 4}";
                    int dif = 0;
                    for (int i = 0; i < conv.Length; i++)
                        if (conv[i].r != orig[4 * i] || conv[i].g != orig[4 * i + 1] || conv[i].b != orig[4 * i + 2] || conv[i].a != orig[4 * i + 3]) dif++;
                    return dif == 0 ? "ok" : $"{dif} pixels diferentes de {conv.Length}";
                }
                finally { UnityEngine.Object.DestroyImmediate(t); }
            }
            case 83:   // áudio: bytes Ogg iguais
            {
                string arq = Path.Combine(Raiz, "client", ArquivoDe(bundle, caminho, ".ogg"));
                if (!File.Exists(arq)) return "OGG ausente";
                byte[] orig = d["audio data"] as byte[];
                byte[] conv = File.ReadAllBytes(arq);
                return orig != null && orig.SequenceEqual(conv) ? "ok" : $"bytes diferentes ({conv.Length} contra {orig?.Length})";
            }
            case 1:    // modelo: objetos, renderizadores e peles da hierarquia
            {
                var pf = AssetDatabase.LoadAssetAtPath<GameObject>(ArquivoDe(bundle, caminho, ".prefab"));
                if (pf == null) return "prefab ausente";
                var (gos, rend, pele) = ContaOriginal(sf, o, loja);
                int cGos = pf.GetComponentsInChildren<Transform>(true).Length;
                int cRend = pf.GetComponentsInChildren<MeshRenderer>(true).Length;
                int cPele = pf.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length;
                return cGos == gos && cRend == rend && cPele == pele ? "ok" : $"objetos {cGos}/{gos}, renderizadores {cRend}/{rend}, peles {cPele}/{pele} (convertido/original)";
            }
            case 21:   // material: textura principal com o mesmo nome do original
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>(ArquivoDe(bundle, caminho, ".mat"));
                if (m == null) return "material ausente";
                // o Unity renomeia o asset principal com o nome do arquivo; compara a textura principal
                string origTex = null;
                foreach (object par in (object[])((Dict)d["m_SavedProperties"])["m_TexEnvs"])
                {
                    var pd = (Dict)par;
                    // no Unity 2.5 a chave é um FastPropertyName (Dict com "name"), não um texto
                    object chave = pd["first"];
                    string nomeProp = chave as string ?? (chave is Dict cd && cd.TryGetValue("name", out object nn) ? nn as string : null);
                    if (nomeProp != "_MainTex") continue;
                    var (tsf, to) = loja.Resolve(sf, ((Dict)pd["second"])["m_Texture"]);
                    if (to != null) origTex = (string)loja.Le(tsf, to)["m_Name"];
                }
                string convTex = m.mainTexture ? m.mainTexture.name : null;
                string Sem(string x) => x == null ? null : Path.GetFileNameWithoutExtension(x).ToLowerInvariant();
                return Sem(convTex) == Sem(origTex) ? "ok" : $"textura principal {convTex ?? "-"} contra {origTex ?? "-"}";
            }
            case 114:  // tabela: tamanho de cada lista de primeiro nível igual ao original
            {
                var so = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ArquivoDe(bundle, caminho, ".asset"));
                if (so == null) return "tabela ausente";
                var dif = new List<string>();
                foreach (var kv in d)
                {
                    var f = so.GetType().GetField(kv.Key, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                    if (f == null) continue;
                    object v = f.GetValue(so);
                    if (kv.Value is object[] arr && v is Array conv && arr.Length != conv.Length) dif.Add($"{kv.Key} {conv.Length}/{arr.Length}");
                    if (kv.Value is Dict sub)
                        foreach (var skv in sub)
                        {
                            var sf2 = v?.GetType().GetField(skv.Key, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                            if (sf2 != null && skv.Value is object[] arr2 && sf2.GetValue(v) is Array conv2 && arr2.Length != conv2.Length) dif.Add($"{kv.Key}.{skv.Key} {conv2.Length}/{arr2.Length}");
                        }
                }
                return dif.Count == 0 ? "ok" : string.Join("; ", dif);
            }
            default: return null;
        }
    }

    // Conta GameObjects, MeshRenderers (23 com MeshFilter 33) e SkinnedMeshRenderers (137) da hierarquia original.
    static (int, int, int) ContaOriginal(SerializedFile sf, ObjectInfo go, S5.Loja loja)
    {
        int gos = 0, rend = 0, pele = 0;
        var pilha = new Stack<(SerializedFile, ObjectInfo)>();
        pilha.Push((sf, go));
        while (pilha.Count > 0)
        {
            var (gsf, g) = pilha.Pop();
            gos++;
            bool temMalha = false, temRender = false;
            foreach (object c in (object[])loja.Le(gsf, g)["m_Component"])
            {
                var p = (Dict)c; int cl = Convert.ToInt32(p["first"]);
                if (cl == 33) temMalha = true;
                if (cl == 23) temRender = true;
                if (cl == 137) pele++;
                if (cl != 4) continue;
                var (tsf, t) = loja.Resolve(gsf, p["second"]);
                if (t == null) continue;
                foreach (object filho in (object[])loja.Le(tsf, t)["m_Children"])
                {
                    var (fsf, f) = loja.Resolve(tsf, filho);
                    if (f == null) continue;
                    var (gfsf, gf) = loja.Resolve(fsf, loja.Le(fsf, f)["m_GameObject"]);
                    if (gf != null) pilha.Push((gfsf, gf));
                }
            }
            if (temMalha && temRender) rend++;
        }
        return (gos, rend, pele);
    }
}
