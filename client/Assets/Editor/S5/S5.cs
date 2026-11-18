// S5: importador de teste dos assets originais. Rodar em modo batch, com GPU:
//   Unity -batchmode -projectPath client -executeMethod S5.Controle -quit
// Grava prints e um relatório em tests/bench/2026-11-16-s5-assets-reconstruidos/prints/.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using OpenFusion.Unity25;
using UnityEditor;
using UnityEngine;

public static partial class S5
{
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
    static string Assets25 => Path.Combine(Raiz, "game-assets/beta-20100104");
    static string Saida => Path.Combine(Raiz, "tests/bench/2026-11-16-s5-assets-reconstruidos/prints");

    // Passo 1: controle positivo. Malhas de personagem em bind pose, sem skinning.
    public static void Controle()
    {
        Executa(() =>
        {
            SerializedFile sf = AbreBundle("CharacterSelection.resourceFile");
            var porId = sf.Objects.ToDictionary(o => o.PathId);
            var relatorio = new StringBuilder("malha\tvertices_arquivo\tvertices_lidos\ttriangulos\tossos\tsubmalhas\n");
            var malhas = new List<Mesh>();
            var vistas = new HashSet<long>();
            foreach (ObjectInfo smr in sf.Objects.Where(o => o.ClassId == 137))
            {
                var d = sf.ReadObject(smr, out _);
                long idMalha = Convert.ToInt64(((Dictionary<string, object>)d["m_Mesh"])["m_PathID"]);
                if (!vistas.Add(idMalha) || !porId.TryGetValue(idMalha, out ObjectInfo om)) continue;
                var dm = sf.ReadObject(om, out _);
                Mesh25 m25 = Mesh25.From(dm);
                int noArquivo = VerticesNoArquivo(dm);
                Mesh m = ParaUnity(m25);
                int tri = m25.SubmeshTriangles.Sum(t => t.Length) / 3;
                relatorio.Append($"{m25.Name}\t{noArquivo}\t{m25.Positions.Length / 3}\t{tri}\t{m25.BindPose?.Length ?? 0}\t{m25.SubmeshTriangles.Length}\n");
                malhas.Add(m);
                if (malhas.Count == 12) break;
            }
            Directory.CreateDirectory(Saida);
            File.WriteAllText(Path.Combine(Saida, "01-controle-contagens.tsv"), relatorio.ToString());
            RenderizaGrade(malhas, Path.Combine(Saida, "01-controle-bind-pose.png"));
            Debug.Log("[S5] controle: " + malhas.Count + " malhas\n" + relatorio);
        });
    }

    // Passo 2: esqueleto e animação. Recria a hierarquia de objetos do arquivo, liga ossos,
    // pesos e bind poses, converte o clipe original em AnimationClip legado e amostra.
    public static void Esqueleto()
    {
        Executa(() =>
        {
            string[] alvos = { "m_shirt_steampunkcoat", "m_pants_skwidsquadpants", "m_shoes_forestdwellerbooties", "back_plumber" };
            Cena cena = new Cena(AbreBundle("CharacterSelection.resourceFile"));
            var linhas = new List<List<GameObject>>();
            var rel = new StringBuilder("peca\tossos\tossos_ligados\tclipe\tduracao_s\tcurvas\n");
            int x = 0;
            foreach (string alvo in alvos)
            {
                long raizId = cena.RaizComNome(alvo);
                if (raizId == 0) { rel.Append(alvo + "\tnão achada\n"); continue; }
                GameObject raiz = cena.Instancia(raizId);
                var (clipe, curvas, nomeClipe) = cena.ClipeDe(raizId);
                var smr = raiz.GetComponentInChildren<SkinnedMeshRenderer>();
                int ligados = smr == null ? 0 : smr.bones.Count(b => b != null);
                rel.Append($"{alvo}\t{smr?.bones.Length ?? 0}\t{ligados}\t{nomeClipe}\t{(clipe ? clipe.length : 0f):0.00}\t{curvas}\n");
                var col = new List<GameObject> { Assa(raiz, "pose do arquivo") };
                if (clipe != null)
                {
                    clipe.SampleAnimation(raiz, 0f); col.Add(Assa(raiz, "clipe t=0"));
                    clipe.SampleAnimation(raiz, clipe.length * 0.5f); col.Add(Assa(raiz, "clipe meio"));
                }
                UnityEngine.Object.DestroyImmediate(raiz);
                linhas.Add(col); x++;
            }
            Directory.CreateDirectory(Saida);
            File.WriteAllText(Path.Combine(Saida, "02-esqueleto-relatorio.tsv"), rel.ToString());
            RenderizaColunas(linhas, Path.Combine(Saida, "02-esqueleto-animacao.png"));
            Debug.Log("[S5] esqueleto:\n" + rel);
        });
    }

    // Congela o estado atual dos SkinnedMeshRenderer numa malha estática, para renderizar.
    static GameObject Assa(GameObject raiz, string rotulo)
    {
        var copia = new GameObject(raiz.name + " | " + rotulo);
        var mat = new Material(Shader.Find("Standard")) { color = new Color(0.82f, 0.8f, 0.78f) };
        foreach (SkinnedMeshRenderer smr in raiz.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            var m = new Mesh();
            smr.BakeMesh(m, true);
            var go = new GameObject(smr.name);
            go.transform.SetParent(copia.transform, false);
            go.transform.SetPositionAndRotation(smr.transform.position, smr.transform.rotation);
            go.AddComponent<MeshFilter>().sharedMesh = m;
            go.AddComponent<MeshRenderer>().sharedMaterials = Enumerable.Repeat(mat, Math.Max(1, m.subMeshCount)).ToArray();
        }
        return copia;
    }

    static void RenderizaColunas(List<List<GameObject>> linhas, string arquivo)
    {
        float passo = 0f;
        foreach (var l in linhas) foreach (var g in l) passo = Mathf.Max(passo, Limites(g).size.magnitude);
        for (int i = 0; i < linhas.Count; i++)
            for (int j = 0; j < linhas[i].Count; j++)
            {
                GameObject g = linhas[i][j];
                Bounds b = Limites(g);
                g.transform.position += new Vector3(j * passo, -i * passo, 0f) - b.center;
            }
        Bounds total = new Bounds(Vector3.zero, Vector3.zero); bool primeiro = true;
        foreach (var l in linhas) foreach (var g in l) { Bounds b = Limites(g); if (primeiro) { total = b; primeiro = false; } else total.Encapsulate(b); }
        var luz = new GameObject("luz").AddComponent<Light>();
        luz.type = LightType.Directional; luz.transform.rotation = Quaternion.Euler(25f, 160f, 0f);
        var cam = new GameObject("camera").AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.25f, 0.27f, 0.3f);
        cam.orthographic = true;
        cam.orthographicSize = Mathf.Max(total.extents.y, total.extents.x * 9f / 16f) * 1.1f;
        // olha para -Z: a frente dos personagens do FusionFall
        cam.transform.position = total.center + Vector3.forward * (total.extents.z + 10f);
        cam.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        cam.nearClipPlane = 0.01f; cam.farClipPlane = total.size.z + 100f;
        Captura(cam, arquivo, 1600, 900);
    }

    static Bounds Limites(GameObject g)
    {
        var rs = g.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return new Bounds(g.transform.position, Vector3.one);
        Bounds b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }

    // Grafo de cena de um arquivo serializado v6: GameObject, Transform, SkinnedMeshRenderer, Animation.
    sealed class Cena
    {
        readonly SerializedFile sf;
        readonly Dictionary<long, ObjectInfo> porId;
        readonly Dictionary<long, Dictionary<string, object>> cache = new Dictionary<long, Dictionary<string, object>>();
        readonly Dictionary<long, Transform> transforms = new Dictionary<long, Transform>();

        public Cena(SerializedFile sf) { this.sf = sf; porId = sf.Objects.ToDictionary(o => o.PathId); }

        public Dictionary<string, object> Le(long id)
        {
            if (!cache.TryGetValue(id, out var d)) { d = sf.ReadObject(porId[id], out _); cache[id] = d; }
            return d;
        }

        static long Id(object pptr) => pptr is Dictionary<string, object> p ? Convert.ToInt64(p["m_PathID"]) : 0;
        static Dictionary<string, object> O(object o) => (Dictionary<string, object>)o;
        static object[] A(object o) => (object[])o;

        // Componentes de um GameObject: lista de pares (classId, PPtr).
        public IEnumerable<(int classe, long id)> Componentes(long goId)
        {
            foreach (object c in A(Le(goId)["m_Component"]))
            {
                var p = O(c);
                yield return (Convert.ToInt32(p["first"]), Id(p["second"]));
            }
        }

        public long RaizComNome(string nome)
        {
            foreach (ObjectInfo o in sf.Objects.Where(o => o.ClassId == 1))
            {
                var d = Le(o.PathId);
                if ((string)d["m_Name"] != nome) continue;
                long tr = Componentes(o.PathId).First(c => c.classe == 4).id;
                if (Id(Le(tr)["m_Father"]) == 0) return o.PathId;
            }
            return 0;
        }

        public GameObject Instancia(long goId)
        {
            transforms.Clear();
            long trId = Componentes(goId).First(c => c.classe == 4).id;
            GameObject raiz = CriaArvore(trId, null);
            foreach (var par in transforms.ToList()) LigaComponentes(par.Value.gameObject, Id(Le(par.Key)["m_GameObject"]));
            return raiz;
        }

        GameObject CriaArvore(long trId, Transform pai)
        {
            var t = Le(trId);
            var go = new GameObject((string)Le(Id(t["m_GameObject"]))["m_Name"]);
            go.transform.SetParent(pai, false);
            go.transform.localPosition = V3(t["m_LocalPosition"]);
            go.transform.localRotation = Q(t["m_LocalRotation"]);
            go.transform.localScale = V3(t["m_LocalScale"]);
            transforms[trId] = go.transform;
            foreach (object filho in A(t["m_Children"])) CriaArvore(Id(filho), go.transform);
            return go;
        }

        void LigaComponentes(GameObject go, long goId)
        {
            foreach (var (classe, id) in Componentes(goId))
            {
                if (classe != 137) continue;
                var d = Le(id);
                Mesh25 m25 = Mesh25.From(Le(Id(d["m_Mesh"])));
                Mesh m = ParaUnity(m25);
                int n = m25.Positions.Length / 3;
                if (m25.BoneIdx != null && m25.BoneIdx.Length == n * 4)
                {
                    var pesos = new BoneWeight[n];
                    for (int i = 0; i < n; i++)
                        pesos[i] = new BoneWeight
                        {
                            boneIndex0 = m25.BoneIdx[4 * i], boneIndex1 = m25.BoneIdx[4 * i + 1], boneIndex2 = m25.BoneIdx[4 * i + 2], boneIndex3 = m25.BoneIdx[4 * i + 3],
                            weight0 = m25.BoneW[4 * i], weight1 = m25.BoneW[4 * i + 1], weight2 = m25.BoneW[4 * i + 2], weight3 = m25.BoneW[4 * i + 3],
                        };
                    m.boneWeights = pesos;
                }
                m.bindposes = m25.BindPose.Select(Matriz).ToArray();
                var smr = go.AddComponent<SkinnedMeshRenderer>();
                smr.sharedMesh = m;
                smr.bones = A(d["m_Bones"]).Select(b => transforms.TryGetValue(Id(b), out var tr) ? tr : null).ToArray();
                smr.updateWhenOffscreen = true;
            }
        }

        public (AnimationClip clipe, int curvas, string nome) ClipeDe(long goId)
        {
            foreach (var (classe, id) in Componentes(goId))
            {
                if (classe != 111) continue;
                var a = Le(id);
                long clipId = Id(a["m_Animation"]);
                if (clipId == 0) clipId = A(a["m_Animations"]).Select(Id).FirstOrDefault(i => i != 0);
                if (clipId == 0) return (null, 0, "");
                Clip25 c25 = Clip25.From(Le(clipId));
                var clipe = new AnimationClip { legacy = true, name = c25.Name };
                int n = 0;
                foreach (ScalarCurve sc in ClipCurves.Build(c25, true))
                {
                    var keys = new Keyframe[sc.T.Length];
                    for (int k = 0; k < keys.Length; k++) keys[k] = new Keyframe(sc.T[k], sc.V[k], sc.In != null ? sc.In[k] : 0f, sc.Out != null ? sc.Out[k] : 0f);
                    clipe.SetCurve(sc.Path, typeof(Transform), sc.Property, new AnimationCurve(keys));
                    n++;
                }
                clipe.EnsureQuaternionContinuity();
                return (clipe, n, c25.Name);
            }
            return (null, 0, "");
        }

        static Vector3 V3(object o) { var d = O(o); return new Vector3(Convert.ToSingle(d["x"]), Convert.ToSingle(d["y"]), Convert.ToSingle(d["z"])); }
        static Quaternion Q(object o) { var d = O(o); return new Quaternion(Convert.ToSingle(d["x"]), Convert.ToSingle(d["y"]), Convert.ToSingle(d["z"]), Convert.ToSingle(d["w"])); }
        static Matrix4x4 Matriz(float[] f)
        {
            var m = new Matrix4x4();
            for (int k = 0; k < 16; k++) m[k / 4, k % 4] = f[k];
            return m;
        }
    }

    static void Executa(Action passo)
    {
        int codigo = 0;
        try { passo(); }
        catch (Exception e) { Debug.LogError("[S5] falhou: " + e); codigo = 1; }
        EditorApplication.Exit(codigo);
    }

    static SerializedFile AbreBundle(string nome)
    {
        var b = UnityWebBundle.Parse(File.ReadAllBytes(Path.Combine(Assets25, nome)));
        return SerializedFile.Parse(b.Files.Values.OrderByDescending(f => f.Length).First());
    }

    // Número de vértices declarado no arquivo, antes de decodificar.
    static int VerticesNoArquivo(Dictionary<string, object> dm)
    {
        if (Convert.ToInt32(dm["m_MeshCompression"]) == 0) return ((object[])dm["m_Vertices"]).Length;
        var c = (Dictionary<string, object>)dm["m_CompressedMesh"];
        var v = (Dictionary<string, object>)c["m_Vertices"];
        return Convert.ToInt32(v["m_NumItems"]) / 3;
    }

    static Mesh ParaUnity(Mesh25 m)
    {
        int n = m.Positions.Length / 3;
        var mesh = new Mesh { name = m.Name, indexFormat = n > 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        var pos = new Vector3[n];
        for (int i = 0; i < n; i++) pos[i] = new Vector3(m.Positions[3 * i], m.Positions[3 * i + 1], m.Positions[3 * i + 2]);
        mesh.vertices = pos;
        if (m.Normals != null && m.Normals.Length == n * 3)
        {
            var nor = new Vector3[n];
            for (int i = 0; i < n; i++) nor[i] = new Vector3(m.Normals[3 * i], m.Normals[3 * i + 1], m.Normals[3 * i + 2]);
            mesh.normals = nor;
        }
        if (m.UV != null && m.UV.Length == n * 2)
        {
            var uv = new Vector2[n];
            for (int i = 0; i < n; i++) uv[i] = new Vector2(m.UV[2 * i], m.UV[2 * i + 1]);
            mesh.uv = uv;
        }
        if (m.UV1 != null && m.UV1.Length == n * 2) { var uv1 = new Vector2[n]; for (int i = 0; i < n; i++) uv1[i] = new Vector2(m.UV1[2 * i], m.UV1[2 * i + 1]); mesh.uv2 = uv1; }
        if (m.Colors != null && m.Colors.Length == n * 4) { var cor = new Color32[n]; for (int i = 0; i < n; i++) cor[i] = new Color32(m.Colors[4 * i], m.Colors[4 * i + 1], m.Colors[4 * i + 2], m.Colors[4 * i + 3]); mesh.colors32 = cor; }
        if (m.Tangents != null && m.Tangents.Length == n * 4) { var tg = new Vector4[n]; for (int i = 0; i < n; i++) tg[i] = new Vector4(m.Tangents[4 * i], m.Tangents[4 * i + 1], m.Tangents[4 * i + 2], m.Tangents[4 * i + 3]); mesh.tangents = tg; }
        mesh.subMeshCount = m.SubmeshTriangles.Length;
        for (int s = 0; s < m.SubmeshTriangles.Length; s++) mesh.SetTriangles(m.SubmeshTriangles[s], s, false);
        // conteúdo byte a byte (E5): sem normais inventadas; a caixa é a do original
        mesh.bounds = new Bounds(new Vector3(m.AabbCenter[0], m.AabbCenter[1], m.AabbCenter[2]), 2f * new Vector3(m.AabbExtent[0], m.AabbExtent[1], m.AabbExtent[2]));
        return mesh;
    }

    static void RenderizaGrade(List<Mesh> malhas, string arquivo)
    {
        var raiz = new GameObject("S5-grade");
        var mat = new Material(Shader.Find("Standard")) { color = new Color(0.8f, 0.8f, 0.8f) };
        int colunas = 6; float passo = 0f;
        foreach (Mesh m in malhas) passo = Mathf.Max(passo, m.bounds.size.magnitude);
        for (int i = 0; i < malhas.Count; i++)
        {
            var go = new GameObject(malhas[i].name);
            go.transform.SetParent(raiz.transform);
            go.AddComponent<MeshFilter>().sharedMesh = malhas[i];
            go.AddComponent<MeshRenderer>().sharedMaterials = Enumerable.Repeat(mat, malhas[i].subMeshCount).ToArray();
            go.transform.position = new Vector3((i % colunas) * passo, -(i / colunas) * passo, 0f) - malhas[i].bounds.center;
        }
        Bounds total = new Bounds(raiz.transform.GetChild(0).position, Vector3.zero);
        foreach (Renderer r in raiz.GetComponentsInChildren<Renderer>()) total.Encapsulate(r.bounds);

        var luz = new GameObject("luz").AddComponent<Light>();
        luz.type = LightType.Directional;
        luz.transform.rotation = Quaternion.Euler(30f, 20f, 0f);
        var cam = new GameObject("camera").AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.25f, 0.27f, 0.3f);
        cam.orthographic = true;
        cam.orthographicSize = Mathf.Max(total.extents.y, total.extents.x * 9f / 16f) * 1.1f;
        cam.transform.position = total.center - Vector3.forward * (total.extents.z + 10f);
        cam.transform.rotation = Quaternion.identity;
        cam.nearClipPlane = 0.01f; cam.farClipPlane = total.size.z + 100f;
        Captura(cam, arquivo, 1600, 900);
    }

    static void Captura(Camera cam, string arquivo, int w, int h, int aa = 4)
    {
        var rt = new RenderTexture(w, h, 24) { antiAliasing = aa };
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        File.WriteAllBytes(arquivo, tex.EncodeToPNG());
        RenderTexture.active = null;
        cam.targetTexture = null;
    }
}
