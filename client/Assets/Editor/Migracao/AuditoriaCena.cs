// Portão P1b, objetos de cena (volta 1 do laço de docs/COBERTURA.md): a árvore de cada tile convertido, objeto por
// objeto, contra a árvore original lida do arquivo da cena. Cada objeto vira registros canônicos (texto com os bits
// de cada float): GameObject (ativo, camada, etiqueta), Transform (posição, rotação, escala) e cada componente.
// Registro = caminho na árvore (nome[índice entre irmãos]) + tipo; o valor tem de ser igual nos dois lados.
// Adaptações documentadas (aplicadas igual nos dois lados): MeshCollider trigger ou com Rigidbody dinâmico vira
// convexo (PhysX 3+ não aceita trigger côncavo); o script Terrain do 2.x vira o componente Terrain; as partículas
// (classes 15, 12 e 26) viram um ParticleSystem por emissor.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using OpenFusion.Unity25;
using UnityEditor;
using UnityEngine;
using Dict = System.Collections.Generic.Dictionary<string, object>;

public static class AuditoriaCena
{
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));

    // ---------- identidade de asset (original: arquivo#pathId; convertido: pelo mapa do conversor) ----------
    static Dictionary<string, Dictionary<long, string>> porGuid;
    static void LeMapa()
    {
        porGuid = new Dictionary<string, Dictionary<long, string>>();
        string d = Path.Combine(Raiz, "derived/hash");
        foreach (string f in Directory.Exists(d) ? Directory.GetFiles(d, "mapa-*.tsv") : new string[0])
            foreach (string l in File.ReadAllLines(f))
            {
                var p = l.Split('\t');
                if (p.Length != 5) continue;
                if (!porGuid.TryGetValue(p[3], out var m)) porGuid[p[3]] = m = new Dictionary<long, string>();
                m[long.Parse(p[4])] = p[1] + "#" + p[2];
            }
    }
    static string Id(UnityEngine.Object o)
    {
        if (o == null) return "nulo";
        return AssetDatabase.TryGetGUIDAndLocalFileIdentifier(o, out string g, out long lf) && porGuid.TryGetValue(g, out var m) && m.TryGetValue(lf, out string id) ? id : "fora-do-mapa:" + o.name;
    }
    static string IdOriginal(S5.Loja loja, SerializedFile sf, object pptr)
    {
        if (!(pptr is Dict d) || Convert.ToInt64(d["m_PathID"]) == 0) return "nulo";
        var (tsf, to) = loja.Resolve(sf, d);
        return to == null ? "ausente" : loja.NomeDe(tsf) + "#" + to.PathId;
    }

    static string B(float f) => BitConverter.SingleToInt32Bits(f).ToString("x8");
    static string V(Vector3 v) => B(v.x) + "," + B(v.y) + "," + B(v.z);
    static string Q(Quaternion q) => B(q.x) + "," + B(q.y) + "," + B(q.z) + "," + B(q.w);
    static float F(object o) => Convert.ToSingle(o);
    static bool Bo(object o) => o is bool b ? b : Convert.ToInt32(o) != 0;
    static string V3(object o) { var d = (Dict)o; return B(F(d["x"])) + "," + B(F(d["y"])) + "," + B(F(d["z"])); }
    static string Q4(object o) { var d = (Dict)o; return B(F(d["x"])) + "," + B(F(d["y"])) + "," + B(F(d["z"])) + "," + B(F(d["w"])); }

    internal static int Audita(string pasta)
    {
        LeMapa();
        var loja = new S5.Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
        // etiquetas do projeto (20000 + i) na ordem do TagManager original, como o conversor usa
        SerializedFile md = loja.Arquivo("maindata");
        ObjectInfo tm = md?.Objects.FirstOrDefault(x => x.ClassId == 78);
        if (tm != null && loja.Le(md, tm).TryGetValue("tags", out object tg) && tg is object[] lista)
            S5.Mundo.TagsDoProjeto = lista.Select(x => x as string ?? "").ToArray();
        var porTipo = new SortedDictionary<string, (long total, long iguais)>(StringComparer.Ordinal);
        var exemplos = new StringBuilder("tile\tregistro\toriginal\tconvertido\n");
        var exPorTipo = new Dictionary<string, int>();
        long totalDiv = 0;
        int i = 0;
        foreach (string tile in ConverteMundo.Tiles())
        {
            var o = new Dictionary<string, string>(); var c = new Dictionary<string, string>();
            SerializedFile sf = loja.Arquivo("buildplayer-" + tile.ToLowerInvariant());
            if (sf != null)
            {
                var raizes = sf.Objects.Where(x => x.ClassId == 4).Where(x => Convert.ToInt64(((Dict)loja.Le(sf, x)["m_Father"])["m_PathID"]) == 0).ToList();
                var irmaos = new Dictionary<string, int>();
                foreach (ObjectInfo t in raizes) Original(loja, sf, t, "", irmaos, o);
            }
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Convertido/" + tile + ".prefab");
            if (pf != null)
            {
                var irmaos = new Dictionary<string, int>();
                foreach (Transform t in pf.transform) Convertido(t, "", irmaos, c);
            }
            foreach (string k in o.Keys.Union(c.Keys))
            {
                string tipo = k.Substring(k.LastIndexOf('\t') + 1);
                porTipo.TryGetValue(tipo, out var v); v.total++;
                o.TryGetValue(k, out string vo); c.TryGetValue(k, out string vc);
                if (vo == vc) v.iguais++;
                else
                {
                    totalDiv++;
                    exPorTipo.TryGetValue(tipo, out int n); exPorTipo[tipo] = n + 1;
                    if (n < 40) exemplos.Append(tile).Append('\t').Append(k.Replace('\t', ' ')).Append('\t').Append(vo ?? "(não existe)").Append('\t').Append(vc ?? "(não existe)").Append('\n');
                }
                porTipo[tipo] = v;
            }
            if (++i % 10 == 0) EditorUtility.UnloadUnusedAssetsImmediate();
        }
        var r = new StringBuilder($"Hash da árvore dos tiles (P1b, objetos de cena): veredito {(totalDiv == 0 ? "PASSOU" : "FALHOU")}; registros divergentes {totalDiv}\n");
        r.AppendLine("registro\ttotal\tiguais\tdivergem");
        foreach (var kv in porTipo) r.AppendLine($"{kv.Key}\t{kv.Value.total}\t{kv.Value.iguais}\t{kv.Value.total - kv.Value.iguais}");
        Directory.CreateDirectory(pasta);
        File.WriteAllText(Path.Combine(pasta, "cena-resumo.txt"), r.ToString());
        File.WriteAllText(Path.Combine(pasta, "cena-divergencias.tsv"), exemplos.ToString());
        Debug.Log("[cena] " + r);
        return (int)Math.Min(totalDiv, int.MaxValue);
    }

    static string Caminho(string pai, string nome, Dictionary<string, int> irmaos)
    {
        string k = pai + "/" + nome;
        irmaos.TryGetValue(k, out int n); irmaos[k] = n + 1;
        return k + "[" + n + "]";
    }

    // ---------- lado original ----------
    static void Original(S5.Loja loja, SerializedFile sf, ObjectInfo t, string pai, Dictionary<string, int> irmaos, Dictionary<string, string> r)
    {
        Dict td = loja.Le(sf, t);
        var (gsf, go) = loja.Resolve(sf, td["m_GameObject"]);
        if (go == null) return;
        Dict g = loja.Le(gsf, go);
        string cam = Caminho(pai, (string)g["m_Name"], irmaos);
        r[cam + "\tobjeto"] = $"ativo={Bo(g["m_IsActive"])} camada={Convert.ToInt32(g["m_Layer"])} etiqueta={Convert.ToInt32(g["m_Tag"])}";
        r[cam + "\ttransform"] = V3(td["m_LocalPosition"]) + "|" + Q4(td["m_LocalRotation"]) + "|" + V3(td["m_LocalScale"]);
        var comps = new List<(int cls, Dict d, SerializedFile csf)>();
        foreach (object x in (object[])g["m_Component"])
        {
            var p = (Dict)x; int cls = Convert.ToInt32(p["first"]);
            var (csf, co) = loja.Resolve(gsf, p["second"]);
            if (co != null && cls != 4) comps.Add((cls, loja.Le(csf, co), csf));
        }
        bool rbDinamico = comps.Any(k => k.cls == 54 && !Bo(k.d["m_IsKinematic"]));
        int particulas = comps.Count(k => k.cls == 15);
        var contagem = new Dictionary<string, int>();
        foreach (var (cls, d, csf) in comps.OrderBy(k => k.cls))
        {
            string tipo, valor;
            switch (cls)
            {
                case 33: tipo = "MeshFilter"; valor = IdOriginal(loja, csf, d["m_Mesh"]); break;
                case 23: tipo = "MeshRenderer"; valor = $"en={Bo(d["m_Enabled"])} sombra={Bo(d["m_CastShadows"])} recebe={Bo(d["m_ReceiveShadows"])} mats=" + string.Join(",", ((object[])d["m_Materials"]).Select(m => IdOriginal(loja, csf, m))); break;
                case 64:
                {
                    bool trig = Bo(d["m_IsTrigger"]); bool convexo = Bo(d["m_Convex"]) || trig || rbDinamico;
                    tipo = "MeshCollider"; valor = $"malha={IdOriginal(loja, csf, d["m_Mesh"])} trigger={trig} convexo={convexo}"; break;
                }
                case 135: tipo = "SphereCollider"; valor = $"trigger={Bo(d["m_IsTrigger"])} raio={B(F(d["m_Radius"]))} centro={V3(d["m_Center"])}"; break;
                case 65: tipo = "BoxCollider"; valor = $"trigger={Bo(d["m_IsTrigger"])} tamanho={V3(d["m_Size"])} centro={V3(d["m_Center"])}"; break;
                case 54: tipo = "Rigidbody"; valor = $"massa={B(F(d["m_Mass"]))} arrasto={B(F(d["m_Drag"]))} arrastoAngular={B(F(d["m_AngularDrag"]))} gravidade={Bo(d["m_UseGravity"])} cinematico={Bo(d["m_IsKinematic"])}"; break;
                case 111:
                    tipo = "Animation";
                    valor = $"en={Bo(d["m_Enabled"])} auto={Bo(d["m_PlayAutomatically"])} fisica={Bo(d["m_AnimatePhysics"])} repeticao={Convert.ToInt32(d["m_WrapMode"])} padrao={IdOriginal(loja, csf, d["m_Animation"])} clipes=" + string.Join(",", ((object[])d["m_Animations"]).Select(m => IdOriginal(loja, csf, m)));
                    break;
                case 137: tipo = "SkinnedMeshRenderer"; valor = $"en={Bo(d["m_Enabled"])} malha={IdOriginal(loja, csf, d["m_Mesh"])} ossos={((object[])d["m_Bones"]).Length} mats=" + string.Join(",", ((object[])d["m_Materials"]).Select(m => IdOriginal(loja, csf, m))); break;
                case 154: tipo = "TerrainCollider"; valor = "terreno"; break;
                case 114:
                {
                    if (d.ContainsKey("m_TerrainData")) { tipo = "Terrain"; valor = "terreno"; break; }
                    var (ssf, so) = loja.Resolve(csf, d["m_Script"]);
                    string nome = so != null && loja.Le(ssf, so).TryGetValue("m_ClassName", out object cn) ? cn as string : "?";
                    tipo = "Script"; valor = nome; break;
                }
                case 15: case 12: case 26: continue;
                default: tipo = "classe" + cls; valor = "presente"; break;
            }
            contagem.TryGetValue(tipo, out int n); contagem[tipo] = n + 1;
            r[cam + "\t" + tipo + "#" + n + "\t" + tipo] = valor;
        }
        if (particulas > 0) r[cam + "\tparticulas\tParticulas"] = "emissores=" + particulas;
        var irm = new Dictionary<string, int>();
        foreach (object f in (object[])td["m_Children"])
        {
            var (fsf, fo) = loja.Resolve(sf, f);
            if (fo != null) Original(loja, fsf, fo, cam, irm, r);
        }
    }

    // ---------- lado convertido ----------
    static void Convertido(Transform t, string pai, Dictionary<string, int> irmaos, Dictionary<string, string> r)
    {
        GameObject g = t.gameObject;
        string cam = Caminho(pai, g.name, irmaos);
        r[cam + "\tobjeto"] = $"ativo={g.activeSelf} camada={g.layer} etiqueta={EtiquetaOriginal(g.tag)}";
        r[cam + "\ttransform"] = V(t.localPosition) + "|" + Q(t.localRotation) + "|" + V(t.localScale);
        var contagem = new Dictionary<string, int>();
        int particulas = 0;
        var ordem = g.GetComponents<Component>().Where(k => k != null && !(k is Transform))
            .Select(k => (cls: Classe(k), k)).OrderBy(x => x.cls).ToList();
        foreach (var (cls, k) in ordem)
        {
            string tipo, valor;
            switch (k)
            {
                case MeshFilter mf: tipo = "MeshFilter"; valor = Id(mf.sharedMesh); break;
                case MeshRenderer mr: tipo = "MeshRenderer"; valor = $"en={mr.enabled} sombra={mr.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off} recebe={mr.receiveShadows} mats=" + string.Join(",", mr.sharedMaterials.Select(Id)); break;
                case MeshCollider mc: tipo = "MeshCollider"; valor = $"malha={Id(mc.sharedMesh)} trigger={mc.isTrigger} convexo={mc.convex}"; break;
                case SphereCollider sc: tipo = "SphereCollider"; valor = $"trigger={sc.isTrigger} raio={B(sc.radius)} centro={V(sc.center)}"; break;
                case BoxCollider bc: tipo = "BoxCollider"; valor = $"trigger={bc.isTrigger} tamanho={V(bc.size)} centro={V(bc.center)}"; break;
                case Rigidbody rb: tipo = "Rigidbody"; valor = $"massa={B(rb.mass)} arrasto={B(rb.linearDamping)} arrastoAngular={B(rb.angularDamping)} gravidade={rb.useGravity} cinematico={rb.isKinematic}"; break;
                case Animation an:
                    tipo = "Animation";
                    valor = $"en={an.enabled} auto={an.playAutomatically} fisica={an.animatePhysics} repeticao={(int)an.wrapMode} padrao={Id(an.clip)} clipes=" + string.Join(",", AnimationUtility.GetAnimationClips(g).Select(Id));
                    break;
                case SkinnedMeshRenderer smr: tipo = "SkinnedMeshRenderer"; valor = $"en={smr.enabled} malha={Id(smr.sharedMesh)} ossos={smr.bones.Length} mats=" + string.Join(",", smr.sharedMaterials.Select(Id)); break;
                case TerrainCollider _: tipo = "TerrainCollider"; valor = "terreno"; break;
                case Terrain _: tipo = "Terrain"; valor = "terreno"; break;
                case ParticleSystem _: particulas++; continue;
                case ParticleEmitter _: case ParticleAnimator _: case ParticleRenderer _: case ParticleSystemRenderer _: continue;
                case MonoBehaviour mb: tipo = "Script"; valor = mb.GetType().Name; break;
                default: tipo = "classe" + cls; valor = "presente"; break;
            }
            contagem.TryGetValue(tipo, out int n); contagem[tipo] = n + 1;
            r[cam + "\t" + tipo + "#" + n + "\t" + tipo] = valor;
        }
        if (particulas > 0) r[cam + "\tparticulas\tParticulas"] = "emissores=" + particulas;
        var irm = new Dictionary<string, int>();
        foreach (Transform f in t) Convertido(f, cam, irm, r);
    }

    // Ordem por classe do Unity 2.5, para os dois lados listarem os componentes na mesma ordem.
    static int Classe(Component k) => k is MeshFilter ? 33 : k is MeshRenderer ? 23 : k is SkinnedMeshRenderer ? 137 : k is MeshCollider ? 64
        : k is SphereCollider ? 135 : k is BoxCollider ? 65 : k is Rigidbody ? 54 : k is Animation ? 111 : k is TerrainCollider ? 154
        : k is ParticleSystem || k is ParticleSystemRenderer ? 15 : k is Terrain ? 114 : k is MonoBehaviour ? 114 : 9999;

    // Etiqueta convertida → número do 2.5 (mesma tabela do conversor, ao contrário).
    static int EtiquetaOriginal(string tag)
    {
        switch (tag)
        {
            case "Untagged": return 0; case "Respawn": return 1; case "Finish": return 2; case "EditorOnly": return 3;
            case "MainCamera": return 5; case "Player": return 6; case "GameController": return 7;
        }
        int i = Array.IndexOf(S5.Mundo.TagsDoProjeto, tag);
        return i >= 0 ? 20000 + i : -1;
    }
}
