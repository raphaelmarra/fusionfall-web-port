// Auditoria de conservação dos tiles: compara o original (lido direto do arquivo) com o prefab convertido.
// Mede materiais, malhas e scripts; classifica cada referência do original em nula, resolvida ou
// não resolvida (arquivo ausente), e conta o que o prefab tem.
//   Unity -batchmode -projectPath client -executeMethod AuditoriaConservacao.Roda -quit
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

    public static void Roda()
    {
        var sb = new StringBuilder("tile\torig_objetos\torig_renderers\torig_renderers_desligados\torig_slots\torig_slots_nulos\torig_slots_sem_arquivo\torig_malhas_sem_arquivo\torig_scripts\tconv_renderers\tconv_slots\tconv_slots_nulos\tconv_renderers_sem_malha\tconv_scripts\n");
        var faltaArquivo = new Dictionary<string, int>();
        var scripts = new Dictionary<string, int>();
        var classes = new Dictionary<int, int>();
        long[] tot = new long[13];
        int codigo = 0;
        try
        {
            var loja = new S5.Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
            foreach (string tile in ConverteMundo.Tiles())
            {
                long[] v = new long[13];
                SerializedFile sf = loja.Arquivo("buildplayer-" + tile.ToLowerInvariant());
                if (sf != null)
                    foreach (ObjectInfo o in loja.Objetos(sf))
                    {
                        classes.TryGetValue(o.ClassId, out int nc); classes[o.ClassId] = nc + 1;
                        if (o.ClassId == 1) v[0]++;
                        if (o.ClassId == 23)
                        {
                            Dict d = loja.Le(sf, o);
                            v[1]++;
                            if (d.TryGetValue("m_Enabled", out object en) && !Convert.ToBoolean(en is byte[] b && b.Length == 1 ? b[0] : en)) v[2]++;
                            foreach (object m in (object[])d["m_Materials"])
                            {
                                v[3]++;
                                var p = (Dict)m;
                                if (Convert.ToInt64(p["m_PathID"]) == 0) { v[4]++; continue; }
                                var (msf, mo) = loja.Resolve(sf, p);
                                if (mo == null) { v[5]++; Conta(faltaArquivo, Externo(sf, p)); }
                            }
                        }
                        if (o.ClassId == 33)
                        {
                            var p = (Dict)loja.Le(sf, o)["m_Mesh"];
                            if (Convert.ToInt64(p["m_PathID"]) != 0 && loja.Resolve(sf, p).o == null) { v[6]++; Conta(faltaArquivo, Externo(sf, p)); }
                        }
                        if (o.ClassId == 114)
                        {
                            v[7]++;
                            Dict d = loja.Le(sf, o);
                            string nome = "?";
                            if (d.TryGetValue("m_Script", out object ms))
                            {
                                var (ssf, so) = loja.Resolve(sf, ms);
                                if (so != null && loja.Le(ssf, so).TryGetValue("m_ClassName", out object c)) nome = c as string;
                            }
                            Conta(scripts, nome);
                        }
                    }
                var pf = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Convertido/" + tile + ".prefab");
                if (pf != null)
                {
                    foreach (MeshRenderer r in pf.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        v[8]++;
                        foreach (Material m in r.sharedMaterials) { v[9]++; if (m == null) v[10]++; }
                        var mf = r.GetComponent<MeshFilter>();
                        if (mf == null || mf.sharedMesh == null) v[11]++;
                    }
                    v[12] = pf.GetComponentsInChildren<MonoBehaviour>(true).Length;
                }
                sb.Append(tile).Append('\t').Append(string.Join("\t", v)).Append('\n');
                for (int i = 0; i < 13; i++) tot[i] += v[i];
            }
            sb.Append("TOTAL\t").Append(string.Join("\t", tot)).Append('\n');
            sb.Append("\nARQUIVOS AUSENTES (referências):\n");
            foreach (var kv in faltaArquivo.OrderByDescending(k => k.Value)) sb.Append($"  {kv.Value}\t{kv.Key}\n");
            sb.Append("\nSCRIPTS NAS CENAS DOS TILES (classe: componentes):\n");
            foreach (var kv in scripts.OrderByDescending(k => k.Value)) sb.Append($"  {kv.Value}\t{kv.Key}\n");
            sb.Append("\nCLASSES NAS CENAS DOS TILES (classe: objetos):\n");
            foreach (var kv in classes.OrderByDescending(k => k.Value)) sb.Append($"  {kv.Value}\t{kv.Key}\n");
        }
        catch (Exception e) { sb.Append("FALHOU: " + e); codigo = 1; }
        string pasta = Path.Combine(Raiz, "tests/bench/2026-11-17-inventario");
        Directory.CreateDirectory(pasta);
        File.WriteAllText(Path.Combine(pasta, "conservacao-tiles.tsv"), sb.ToString());
        EditorApplication.Exit(codigo);
    }

    static string Externo(SerializedFile sf, Dict p)
    {
        int fid = Convert.ToInt32(p["m_FileID"]);
        return fid == 0 ? "(mesmo arquivo)" : fid - 1 < sf.Externals.Count ? Path.GetFileName(sf.Externals[fid - 1].ToString()) : "(externo fora da lista)";
    }

    static void Conta(Dictionary<string, int> d, string k) { d.TryGetValue(k, out int n); d[k] = n + 1; }
}
