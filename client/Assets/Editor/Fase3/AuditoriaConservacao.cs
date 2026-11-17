// Auditoria de conservação dos tiles (portão P1 do docs/CONTRATO.md): compara o original, lido direto do
// arquivo, com o prefab convertido, tile por tile. Cada métrica é um par original/convertido; a divergência
// de cada métrica entra no total, e total acima de zero falha a rodada do comando único.
//   Sozinha: Unity -batchmode -projectPath client -executeMethod AuditoriaConservacao.Roda -quit
//   No comando único: fase "auditoria" (Migracao.Rodada).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using OpenFusion.Unity25;
using UnityEditor;
using UnityEngine;
using Dict = System.Collections.Generic.Dictionary<string, object>;

public static class AuditoriaConservacao
{
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));

    // Componentes contados por classe: id da classe no Unity 2.5 → tipo no Unity 6.
    static readonly (int id, string nome, Type tipo)[] Componentes =
    {
        (64, "MeshCollider", typeof(MeshCollider)), (135, "SphereCollider", typeof(SphereCollider)),
        (65, "BoxCollider", typeof(BoxCollider)), (136, "CapsuleCollider", typeof(CapsuleCollider)),
        (54, "Rigidbody", typeof(Rigidbody)), (111, "Animation", typeof(Animation)),
        (137, "SkinnedMeshRenderer", typeof(SkinnedMeshRenderer)), (82, "AudioSource", typeof(AudioSource)),
        (108, "Light", typeof(Light)), (154, "TerrainCollider", typeof(TerrainCollider)),
        (33, "MeshFilter", typeof(MeshFilter)),
    };

    // Métricas em que o convertido pode ter menos nulos que o original (só o excesso conta).
    static readonly HashSet<string> SoExcesso = new HashSet<string> { "slots_nulos", "renderers_sem_malha", "colisor_malha_nula", "pele_malha_nula" };

    public static void Roda()
    {
        int codigo = 0;
        try { codigo = Audita(Path.Combine(Raiz, "tests/bench/2026-11-17-inventario")) == 0 ? 0 : 1; }
        catch (Exception e) { Debug.LogError(e); codigo = 2; }
        EditorApplication.Exit(codigo);
    }

    // Grava auditoria-tiles.tsv e auditoria-resumo.txt em pasta e devolve a divergência total.
    internal static int Audita(string pasta)
    {
        var loja = new S5.Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
        refsO.Clear(); refsC.Clear();
        var nomes = new List<string> { "renderers", "slots", "slots_nulos", "renderers_sem_malha", "colisor_malha_nula", "pele_malha_nula", "clipes", "terreno", "refs_scripts" };
        nomes.AddRange(Componentes.Select(c => c.nome));
        var totO = nomes.ToDictionary(n => n, n => 0L); var totC = nomes.ToDictionary(n => n, n => 0L);
        var div = nomes.ToDictionary(n => n, n => 0L); var tilesDiv = nomes.ToDictionary(n => n, n => 0);
        var scriptsO = new Dictionary<string, long>(); var scriptsC = new Dictionary<string, long>();
        var tsv = new StringBuilder("tile\t" + string.Join("\t", nomes.Select(n => $"{n}_orig\t{n}_conv")) + "\tscripts_orig\tscripts_conv\n");
        var tiles = ConverteMundo.Tiles();
        int i = 0;
        foreach (string tile in tiles)
        {
            var o = nomes.ToDictionary(n => n, n => 0L); var c = nomes.ToDictionary(n => n, n => 0L);
            var so = new Dictionary<string, long>(); var sc = new Dictionary<string, long>();
            SerializedFile sf = loja.Arquivo("buildplayer-" + tile.ToLowerInvariant());
            if (sf != null) LeOriginal(loja, sf, o, so);
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Convertido/" + tile + ".prefab");
            if (pf != null) LeConvertido(pf, c, sc);
            foreach (string n in nomes)
            {
                long d = SoExcesso.Contains(n) ? Math.Max(0, c[n] - o[n]) : Math.Abs(o[n] - c[n]);
                totO[n] += o[n]; totC[n] += c[n]; div[n] += d; if (d > 0) tilesDiv[n]++;
            }
            foreach (var kv in so) Soma(scriptsO, kv.Key, kv.Value);
            foreach (var kv in sc) Soma(scriptsC, kv.Key, kv.Value);
            tsv.Append(tile).Append('\t').Append(string.Join("\t", nomes.Select(n => $"{o[n]}\t{c[n]}")))
               .Append('\t').Append(so.Values.Sum()).Append('\t').Append(sc.Values.Sum()).Append('\n');
            if (++i % 20 == 0) EditorUtility.UnloadUnusedAssetsImmediate();
        }
        long divScripts = scriptsO.Keys.Union(scriptsC.Keys).Sum(k => Math.Abs(Valor(scriptsO, k) - Valor(scriptsC, k)));
        // B31: prefabs gerados por outra versão do conversor contam como divergência
        string versaoGravada = File.Exists(VersaoConversor.Arquivo) ? File.ReadAllText(VersaoConversor.Arquivo).Split('\t')[0] : "(nenhuma)";
        string versaoAtual = VersaoConversor.Atual();
        long divVersao = versaoGravada == versaoAtual ? 0 : 1;
        long total = div.Values.Sum() + divScripts + divVersao;

        var r = new StringBuilder();
        r.AppendLine($"Auditoria de conservação dos tiles ({tiles.Count} tiles). Veredito: {(total == 0 ? "PASSOU" : "FALHOU")}; divergência total {total}.");
        r.AppendLine("métrica\toriginal\tconvertido\tdivergência\ttiles com divergência");
        foreach (string n in nomes) r.AppendLine($"{n}\t{totO[n]}\t{totC[n]}\t{div[n]}\t{tilesDiv[n]}");
        r.AppendLine($"scripts (por classe)\t{scriptsO.Values.Sum()}\t{scriptsC.Values.Sum()}\t{divScripts}\t-");
        r.AppendLine($"versao_conversor\t{versaoAtual.Substring(0, 12)}\t{(versaoGravada.Length >= 12 ? versaoGravada.Substring(0, 12) : versaoGravada)}\t{divVersao}\t-");
        r.AppendLine("\nscripts por classe (original / convertido), só os divergentes:");
        foreach (string k in scriptsO.Keys.Union(scriptsC.Keys).OrderByDescending(k => Valor(scriptsO, k)))
            if (Valor(scriptsO, k) != Valor(scriptsC, k)) r.AppendLine($"  {k}\t{Valor(scriptsO, k)}\t{Valor(scriptsC, k)}");
        r.AppendLine("\nreferências de objeto dos scripts por campo (original / convertido), só os divergentes:");
        foreach (string k in refsO.Keys.Union(refsC.Keys).OrderByDescending(k => Math.Abs(Valor(refsO, k) - Valor(refsC, k))).Take(40))
            if (Valor(refsO, k) != Valor(refsC, k)) r.AppendLine($"  {k}\t{Valor(refsO, k)}\t{Valor(refsC, k)}");
        Directory.CreateDirectory(pasta);
        File.WriteAllText(Path.Combine(pasta, "auditoria-tiles.tsv"), tsv.ToString());
        File.WriteAllText(Path.Combine(pasta, "auditoria-resumo.txt"), r.ToString());
        Debug.Log("[auditoria] " + r);
        return (int)Math.Min(total, int.MaxValue);
    }

    static void LeOriginal(S5.Loja loja, SerializedFile sf, Dictionary<string, long> o, Dictionary<string, long> scripts)
    {
        bool Nulo(object p) => !(p is Dict d) || Convert.ToInt64(d["m_PathID"]) == 0;
        foreach (ObjectInfo ob in loja.Objetos(sf))
        {
            foreach (var comp in Componentes) if (ob.ClassId == comp.id) o[comp.nome]++;
            switch (ob.ClassId)
            {
                case 23:
                    {
                        Dict d = loja.Le(sf, ob); o["renderers"]++;
                        foreach (object m in (object[])d["m_Materials"]) { o["slots"]++; if (Nulo(m)) o["slots_nulos"]++; }
                        break;
                    }
                case 33: if (Nulo(loja.Le(sf, ob)["m_Mesh"])) o["renderers_sem_malha"]++; break;
                case 64: if (Nulo(loja.Le(sf, ob)["m_Mesh"])) o["colisor_malha_nula"]++; break;
                case 137: if (Nulo(loja.Le(sf, ob)["m_Mesh"])) o["pele_malha_nula"]++; break;
                case 111:
                    {
                        Dict d = loja.Le(sf, ob);
                        if (d.TryGetValue("m_Animations", out object arr) && arr is object[] a) o["clipes"] += a.Count(x => !Nulo(x));
                        break;
                    }
                case 114:
                    {
                        Dict d = loja.Le(sf, ob);
                        string nome = "?";
                        if (d.TryGetValue("m_Script", out object ms))
                        {
                            var (ssf, so) = loja.Resolve(sf, ms);
                            if (so != null && loja.Le(ssf, so).TryGetValue("m_ClassName", out object cn)) nome = cn as string ?? "?";
                        }
                        // o script de terreno do 2.x (nos recursos internos do motor, sem nome resolvível) tem
                        // m_TerrainData e vira o componente Terrain nativo (contado em "terreno")
                        if (d.ContainsKey("m_TerrainData")) { o["terreno"]++; break; }
                        Soma(scripts, nome, 1);
                        foreach (var kv in d)
                            if (!S5.Mundo.camposDoMotor.Contains(kv.Key)) { long n = RefsNaoNulas(kv.Value); o["refs_scripts"] += n; Soma(refsO, nome + "." + kv.Key, n); }
                        break;
                    }
            }
        }
    }

    static void LeConvertido(GameObject pf, Dictionary<string, long> c, Dictionary<string, long> scripts)
    {
        foreach (MeshRenderer r in pf.GetComponentsInChildren<MeshRenderer>(true))
        {
            c["renderers"]++;
            foreach (Material m in r.sharedMaterials) { c["slots"]++; if (m == null) c["slots_nulos"]++; }
            var mf = r.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) c["renderers_sem_malha"]++;
        }
        foreach (var comp in Componentes) c[comp.nome] = pf.GetComponentsInChildren(comp.tipo, true).Length;
        c["colisor_malha_nula"] = pf.GetComponentsInChildren<MeshCollider>(true).Count(m => m.sharedMesh == null);
        c["pele_malha_nula"] = pf.GetComponentsInChildren<SkinnedMeshRenderer>(true).Count(m => m.sharedMesh == null);
        c["clipes"] = pf.GetComponentsInChildren<Animation>(true).Sum(a => AnimationUtility.GetAnimationClips(a.gameObject).Count(x => x != null));
        c["terreno"] = pf.GetComponentsInChildren<Terrain>(true).Length;
        foreach (MonoBehaviour mb in pf.GetComponentsInChildren<MonoBehaviour>(true))
        {
            Soma(scripts, mb == null ? "(script ausente)" : mb.GetType().Name, 1);
            if (mb == null) continue;
            var it = new SerializedObject(mb).GetIterator();
            while (it.Next(true))
                if (it.propertyType == SerializedPropertyType.ObjectReference && !CamposDoMotor6.Contains(it.propertyPath.Split('.')[0]) && it.objectReferenceValue != null)
                { c["refs_scripts"]++; Soma(refsC, mb.GetType().Name + "." + it.propertyPath.Split('.')[0], 1); }
        }
    }

    // Referências não nulas (PPtr com m_PathID diferente de zero) dentro de um valor lido do original.
    static long RefsNaoNulas(object v)
    {
        if (v is Dict d)
        {
            if (d.ContainsKey("m_PathID") && d.ContainsKey("m_FileID")) return Convert.ToInt64(d["m_PathID"]) != 0 ? 1 : 0;
            return d.Values.Sum(RefsNaoNulas);
        }
        if (v is object[] a) return a.Sum(RefsNaoNulas);
        return 0;
    }

    // Campos que o Unity 6 grava em todo componente (não são campos do script).
    static readonly HashSet<string> CamposDoMotor6 = new HashSet<string> { "m_ObjectHideFlags", "m_CorrespondingSourceObject",
        "m_PrefabInstance", "m_PrefabAsset", "m_GameObject", "m_Enabled", "m_EditorHideFlags", "m_Script", "m_Name", "m_EditorClassIdentifier" };
    static readonly Dictionary<string, long> refsO = new Dictionary<string, long>(), refsC = new Dictionary<string, long>();

    static void Soma(Dictionary<string, long> d, string k, long v) { d.TryGetValue(k, out long n); d[k] = n + v; }
    static long Valor(Dictionary<string, long> d, string k) => d.TryGetValue(k, out long n) ? n : 0;
}
