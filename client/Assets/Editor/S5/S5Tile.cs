// S5, passos 3 e 4: um tile do mundo com objetos, materiais, texturas, terreno e cor da zona.
//   Unity -batchmode -projectPath client -executeMethod S5.Tile -quit   (variável S5_TILE escolhe o tile)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using OpenFusion.Unity25;
using UnityEditor;
using UnityEngine;
using Dict = System.Collections.Generic.Dictionary<string, object>;

public static partial class S5
{
    public static void Tile()
    {
        Executa(() =>
        {
            string tile = Environment.GetEnvironmentVariable("S5_TILE") ?? "Map_11_09";
            var loja = new Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
            var mundo = new Mundo(loja);
            string interno = tile.StartsWith("Map_") ? "buildplayer-" + tile.ToLowerInvariant() : tile.ToLowerInvariant();
            GameObject raiz = mundo.InstanciaCena(interno);
            mundo.AplicaCorDaZona();
            Directory.CreateDirectory(Saida);
            File.WriteAllText(Path.Combine(Saida, $"04-{tile}-relatorio.txt"), mundo.Relatorio.ToString());
            FotografaTile(raiz, mundo, Path.Combine(Saida, $"04-{tile}"));
            Debug.Log("[S5] tile " + tile + "\n" + mundo.Relatorio);
        });
    }

    static void FotografaTile(GameObject raiz, Mundo mundo, string prefixo)
    {
        Bounds b = new Bounds(); bool primeiro = true;
        foreach (Renderer r in raiz.GetComponentsInChildren<Renderer>())
        {
            if (r.bounds.size.magnitude > 5000f) continue;
            if (primeiro) { b = r.bounds; primeiro = false; } else b.Encapsulate(r.bounds);
        }
        foreach (Terrain t in raiz.GetComponentsInChildren<Terrain>())
        {
            var tb = new Bounds(t.transform.position + t.terrainData.size / 2f, t.terrainData.size);
            if (primeiro) { b = tb; primeiro = false; } else b.Encapsulate(tb);
        }
        var luz = new GameObject("sol").AddComponent<Light>();
        luz.type = LightType.Directional;
        luz.color = mundo.CorDaLuz;
        luz.intensity = 1f;
        luz.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        var cam = new GameObject("camera").AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = mundo.CorDoCeu;
        cam.fieldOfView = 50f;
        cam.nearClipPlane = 1f;
        cam.farClipPlane = 50000f;
        float r0 = b.extents.magnitude;
        // visão geral sem neblina (a neblina original esconde o tile inteiro a esta distância)
        bool neblina = RenderSettings.fog;
        RenderSettings.fog = false;
        cam.transform.position = b.center + new Vector3(-0.6f, 0.75f, -0.6f).normalized * r0 * 1.6f;
        cam.transform.LookAt(b.center);
        Captura(cam, prefixo + "-geral-sem-neblina.png", 1600, 900);
        RenderSettings.fog = neblina;
        // de perto, com a neblina original: câmera atrás e acima de um jogador no centro do tile
        Vector3 alvo = b.center; alvo.y = mundo.AlturaDoChao(alvo) + 4f;
        Vector3 olho = alvo + new Vector3(-30f, 0f, -30f); olho.y = mundo.AlturaDoChao(olho) + 18f;
        cam.transform.position = olho;
        cam.transform.LookAt(alvo);
        Captura(cam, prefixo + "-perto.png", 1600, 900);
        Vector3 olho2 = alvo + new Vector3(-90f, 0f, -90f); olho2.y = mundo.AlturaDoChao(olho2) + 45f;
        cam.transform.position = olho2;
        cam.transform.LookAt(alvo);
        Captura(cam, prefixo + "-medio.png", 1600, 900);

        // Prévia A/B no mesmo ponto: "original" (sem sombra, sem suavização) e "melhorado"
        // (sombra suave, antialiasing 8x, filtro anisotrópico). Só um gosto da Fase 3: lá entram
        // URP, oclusão de ambiente, bloom e os shaders portados.
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
        luz.shadows = LightShadows.None;
        Captura(cam, prefixo + "-AB-original.png", 1600, 900, 1);
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
        QualitySettings.shadowDistance = 400f;
        QualitySettings.shadowResolution = ShadowResolution.VeryHigh;
        luz.shadows = LightShadows.Soft;
        luz.shadowStrength = 0.6f;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = Color.Lerp(mundo.CorDoCeu, Color.white, 0.3f);
        RenderSettings.ambientEquatorColor = mundo.CorDoCeu * 0.7f;
        RenderSettings.ambientGroundColor = mundo.CorDoCeu * 0.35f;
        Captura(cam, prefixo + "-AB-melhorado.png", 1600, 900, 8);
    }

    // Arquivos serializados por nome interno, carregados sob demanda pelo índice de bundles.
    internal sealed class Loja
    {
        readonly Dictionary<string, string> indice = new Dictionary<string, string>();
        readonly Dictionary<string, SerializedFile> arquivos = new Dictionary<string, SerializedFile>();
        readonly Dictionary<SerializedFile, Dictionary<long, ObjectInfo>> objetos = new Dictionary<SerializedFile, Dictionary<long, ObjectInfo>>();
        readonly Dictionary<(SerializedFile, long), Dict> lidos = new Dictionary<(SerializedFile, long), Dict>();
        public readonly HashSet<string> Faltando = new HashSet<string>();

        public Loja(string tsv)
        {
            foreach (string l in File.ReadAllLines(tsv))
            {
                string[] p = l.Split('\t');
                if (p.Length == 2) indice[p[0]] = p[1];
            }
        }

        readonly Dictionary<SerializedFile, string> nomes = new Dictionary<SerializedFile, string>();
        public string NomeDe(SerializedFile sf) => nomes.TryGetValue(sf, out string n) ? n : "?";

        public SerializedFile Arquivo(string interno)
        {
            interno = interno.ToLowerInvariant();
            if (arquivos.TryGetValue(interno, out var sf)) return sf;
            if (!indice.TryGetValue(interno, out string bundle)) { Faltando.Add(interno); return null; }
            var b = UnityWebBundle.Parse(File.ReadAllBytes(Path.Combine(Assets25, bundle)));
            foreach (var kv in b.Files)
            {
                if (kv.Key.EndsWith(".dll")) continue;
                var novo = SerializedFile.Parse(kv.Value);
                arquivos[kv.Key.ToLowerInvariant()] = novo;
                nomes[novo] = kv.Key.ToLowerInvariant();
                objetos[novo] = novo.Objects.ToDictionary(o => o.PathId);
                if (novo.Types.Count == 0 && novo.Objects.Count > 0) semTipos.Add(novo);
            }
            return arquivos.TryGetValue(interno, out sf) ? sf : null;
        }

        public (SerializedFile sf, ObjectInfo o) Resolve(SerializedFile dono, object pptr)
        {
            if (!(pptr is Dict d)) return default;
            int fid = Convert.ToInt32(d["m_FileID"]);
            long pid = Convert.ToInt64(d["m_PathID"]);
            if (pid == 0) return default;
            SerializedFile alvo = fid == 0 ? dono : (fid - 1 < dono.Externals.Count ? Arquivo(Path.GetFileName(dono.Externals[fid - 1])) : null);
            if (alvo == null || !objetos[alvo].TryGetValue(pid, out ObjectInfo o)) return default;
            return (alvo, o);
        }

        // Critério 5 do S5: 32 tiles não trazem descrição de tipos. Os tipos do motor vêm de um tile
        // doador (mesmo build do Unity); os scripts, da mesma classe em outro tile.
        readonly HashSet<SerializedFile> semTipos = new HashSet<SerializedFile>();
        public static readonly string[] Doadores = { "buildplayer-map_05_05", "buildplayer-map_11_09", "buildplayer-map_08_05", "buildplayer-map_15_13", "buildplayer-map_10_12", "buildplayer-map_06_10" };
        Dictionary<int, TypeNode> tiposDoMotor;
        Dictionary<string, TypeNode> tiposDeScript;
        TypeNode cabecalhoMB;
        public int Emprestados, ScriptsSemDoador;

        void PreparaDoadores()
        {
            if (tiposDoMotor != null) return;
            tiposDoMotor = new Dictionary<int, TypeNode>(); tiposDeScript = new Dictionary<string, TypeNode>();
            foreach (string nome in Doadores)
            {
                SerializedFile d = Arquivo(nome);
                if (d == null) continue;
                foreach (var kv in d.Types.Where(k => k.Key >= 0)) if (!tiposDoMotor.ContainsKey(kv.Key)) tiposDoMotor[kv.Key] = kv.Value;
                foreach (var grupo in d.Objects.Where(o => o.ClassId == 114).GroupBy(o => o.TypeId))
                {
                    TypeNode arvore = d.TypeOf(grupo.First());
                    if (arvore == null) continue;
                    if (cabecalhoMB == null) cabecalhoMB = new TypeNode { Type = arvore.Type, Name = arvore.Name, ByteSize = arvore.ByteSize, MetaFlag = arvore.MetaFlag, Children = arvore.Children.Take(4).ToList() };
                    string classe = ClasseDoScript(d, Le(d, grupo.First()));
                    if (classe != null && !tiposDeScript.ContainsKey(classe)) tiposDeScript[classe] = arvore;
                }
            }
        }

        string ClasseDoScript(SerializedFile sf, Dict d)
        {
            var (ssf, so) = Resolve(sf, d["m_Script"]);
            return so == null ? null : (Le(ssf, so).TryGetValue("m_ClassName", out object c) ? c as string : null);
        }

        void Empresta(SerializedFile sf, ObjectInfo o)
        {
            if (sf.TypeOf(o) != null) return;
            PreparaDoadores();
            if (o.ClassId != 114)
            {
                if (tiposDoMotor.TryGetValue(o.ClassId, out TypeNode t)) { sf.Types[o.ClassId] = t; Emprestados++; }
                return;
            }
            sf.Types[o.TypeId] = cabecalhoMB;                 // lê só m_GameObject, m_Enabled, m_Script, m_Name
            string classe = ClasseDoScript(sf, sf.ReadObject(o, out _));
            if (classe != null && tiposDeScript.TryGetValue(classe, out TypeNode completo)) { sf.Types[o.TypeId] = completo; Emprestados++; }
            else ScriptsSemDoador++;                          // fica só com o cabeçalho
        }

        public Dict Le(SerializedFile sf, ObjectInfo o)
        {
            if (semTipos.Contains(sf)) Empresta(sf, o);
            if (!lidos.TryGetValue((sf, o.PathId), out Dict d)) { d = sf.ReadObject(o, out _); lidos[(sf, o.PathId)] = d; }
            return d;
        }

        public IEnumerable<ObjectInfo> Objetos(SerializedFile sf) => sf.Objects;
    }

    internal sealed class Mundo
    {
        readonly Loja loja;
        // Caches compartilhados entre tiles (estáticos): o mesmo objeto original vira um objeto só.
        // Origem: nome interno do arquivo do jogo de onde cada objeto veio (o conversor agrupa por ele).
        static readonly Dictionary<(SerializedFile, long), Mesh> malhas = new Dictionary<(SerializedFile, long), Mesh>();
        static readonly Dictionary<(SerializedFile, long), Material> materiais = new Dictionary<(SerializedFile, long), Material>();
        static readonly Dictionary<(SerializedFile, long), Texture2D> texturas = new Dictionary<(SerializedFile, long), Texture2D>();
        public static readonly Dictionary<UnityEngine.Object, string> Origem = new Dictionary<UnityEngine.Object, string>();
        public static void LimpaCaches() { rendertexturas.Clear(); audios.Clear(); malhasComPele.Clear(); clipes.Clear(); malhas.Clear(); materiais.Clear(); texturas.Clear(); Origem.Clear(); assetsExtras.Clear(); }
        readonly Dictionary<long, Transform> transforms = new Dictionary<long, Transform>();
        readonly List<Terrain> terrenos = new List<Terrain>();
        public readonly StringBuilder Relatorio = new StringBuilder();
        readonly Dictionary<string, int> conta = new Dictionary<string, int>();
        readonly HashSet<string> shaders = new HashSet<string>();
        public Dict corDaZona;
        public Color CorDoCeu = new Color(0.45f, 0.6f, 0.8f), CorDaLuz = Color.white;

        public Mundo(Loja loja) { this.loja = loja; }
        void Soma(string k) { conta.TryGetValue(k, out int n); conta[k] = n + 1; }
        static Dict O(object o) => (Dict)o;
        static object[] A(object o) => (object[])o;

        public GameObject InstanciaCena(string interno)
        {
            SerializedFile sf = loja.Arquivo(interno) ?? throw new Exception("arquivo da cena não encontrado: " + interno);
            var raiz = new GameObject(interno);
            var trs = sf.Objects.Where(o => o.ClassId == 4).ToList();
            var criadosAgora = new List<(SerializedFile, ObjectInfo)>();
            foreach (ObjectInfo t in trs)
            {
                Dict d = loja.Le(sf, t);
                if (Convert.ToInt64(O(d["m_Father"])["m_PathID"]) == 0) CriaArvore(sf, t, raiz.transform, criadosAgora);
            }
            foreach (var (tsf, t) in criadosAgora) LigaComponentes(tsf, ((Transform)criados[(tsf, t.PathId)]).gameObject, loja.Le(tsf, t));
            Relatorio.AppendLine($"cena: {interno}; transforms: {trs.Count}; raízes: {raiz.transform.childCount}");
            foreach (var kv in conta.OrderBy(k => k.Key)) Relatorio.AppendLine($"{kv.Key}: {kv.Value}");
            Relatorio.AppendLine("shaders: " + string.Join(", ", shaders.OrderBy(s => s)));
            Relatorio.AppendLine($"ligação de scripts (classe: componentes, campos salvos, campos preenchidos); referências de cena pendentes: {ReferenciasPendentes}");
            foreach (var kv in Ligacao.OrderByDescending(k => k.Value.componentes)) Relatorio.AppendLine($"  {kv.Key}: {kv.Value.componentes}, {kv.Value.campos}, {kv.Value.preenchidos}");
            Relatorio.AppendLine($"tipos emprestados: {loja.Emprestados}; scripts sem doador: {loja.ScriptsSemDoador}");
            Relatorio.AppendLine("arquivos externos faltando: " + (loja.Faltando.Count == 0 ? "nenhum" : string.Join(", ", loja.Faltando)));
            return raiz;
        }

        // Objetos criados por (arquivo, id): GameObject, Transform e componentes.
        readonly Dictionary<(SerializedFile, long), UnityEngine.Object> criados = new Dictionary<(SerializedFile, long), UnityEngine.Object>();

        void CriaArvore(SerializedFile sf, ObjectInfo t, Transform pai, List<(SerializedFile, ObjectInfo)> lista)
        {
            Dict d = loja.Le(sf, t);
            var (gsf, go) = loja.Resolve(sf, d["m_GameObject"]);
            Dict g = loja.Le(gsf, go);
            var obj = new GameObject((string)g["m_Name"]);
            // Unity 2.5 grava como inativo todo GameObject de arquivo de assets (sharedassets0: 90 de 90;
            // bundles de recursos: 88.765 de 88.765) e o Instantiate ativava a cópia. Só arquivo de cena
            // (maindata, buildplayer-*) traz o flag real. Sem esta regra, o prefab do GameFrame nasce
            // inativo, o Awake não roda e o GlobalManager chama uma tabela de eventos vazia (passo 4a).
            string arqNome = loja.NomeDe(gsf);
            bool deCena = arqNome == "maindata" || arqNome.StartsWith("buildplayer-");
            obj.SetActive(!deCena || Convert.ToBoolean(g["m_IsActive"]));
            if (g.TryGetValue("m_Layer", out object ly)) { int camada = Convert.ToInt32(ly); if (camada >= 0 && camada < 32) obj.layer = camada; }
            if (g.TryGetValue("m_Tag", out object tg)) { string tag = NomeDaTag(Convert.ToInt32(tg)); if (tag != null) try { obj.tag = tag; } catch (UnityException) { Soma("tag sem cadastro: " + tag); } }
            obj.transform.SetParent(pai, false);
            obj.transform.localPosition = V3(d["m_LocalPosition"]);
            Quaternion qo = Q(d["m_LocalRotation"]);
            obj.transform.localRotation = qo;
            if (obj.transform.localRotation != qo || !MesmosBits(obj.transform.localRotation, qo))
            {
                // o setter normaliza (diferença de 1 ULP em 4163 transforms): grava o valor original no campo serializado
                var so = new SerializedObject(obj.transform);
                so.FindProperty("m_LocalRotation").quaternionValue = qo;
                so.ApplyModifiedPropertiesWithoutUndo();
                Soma("rotação gravada sem normalizar");
            }
            obj.transform.localScale = V3(d["m_LocalScale"]);
            transforms[t.PathId] = obj.transform;
            criados[(sf, t.PathId)] = obj.transform;
            criados[(gsf, go.PathId)] = obj;
            lista.Add((sf, t));
            foreach (object f in A(d["m_Children"]))
            {
                var (fsf, fo) = loja.Resolve(sf, f);
                if (fo != null) CriaArvore(fsf, fo, obj.transform, lista);
            }
        }

        void LigaComponentes(SerializedFile sf, GameObject obj, Dict tr)
        {
            var (gsf, go) = loja.Resolve(sf, tr["m_GameObject"]);
            Dict g = loja.Le(gsf, go);
            Mesh malha = null; Material[] mats = null; bool temRenderer = false;
            foreach (object c in A(g["m_Component"]))
            {
                var p = O(c);
                int classe = Convert.ToInt32(p["first"]);
                var (csf, co) = loja.Resolve(gsf, p["second"]);
                if (co == null) { Soma("componente não resolvido"); continue; }
                Dict d = loja.Le(csf, co);
                switch (classe)
                {
                    case 33: malha = MalhaDe(csf, d["m_Mesh"]); break;
                    case 23: temRenderer = true; mats = A(d["m_Materials"]).Select(m => MaterialDe(csf, m)).ToArray(); break;
                    case 114: { var comp = Script(csf, obj, d); if (comp != null) criados[(csf, co.PathId)] = comp; } break;
                    case 137: { var comp = Pele(csf, obj, d); if (comp != null) criados[(csf, co.PathId)] = comp; } break;
                    case 111: { var comp = Animacao(csf, obj, d); if (comp != null) criados[(csf, co.PathId)] = comp; } break;
                    default: { var comp = Nativo(classe, csf, obj, d); if (comp != null) criados[(csf, co.PathId)] = comp; } break;
                }
            }
            var rbDin = obj.GetComponent<Rigidbody>();
            if (rbDin != null && !rbDin.isKinematic)
                foreach (MeshCollider mc in obj.GetComponents<MeshCollider>())
                    if (!mc.convex) { mc.convex = true; Soma("MeshCollider côncavo com Rigidbody dinâmico → convexo"); }
            if (malha != null && temRenderer)
            {
                obj.AddComponent<MeshFilter>().sharedMesh = malha;
                obj.AddComponent<MeshRenderer>().sharedMaterials = mats;
                foreach (object c in A(g["m_Component"]))
                {
                    var p = O(c); int classe = Convert.ToInt32(p["first"]);
                    var (csf, co) = loja.Resolve(gsf, p["second"]);
                    if (co == null) continue;
                    if (classe == 33) criados[(csf, co.PathId)] = obj.GetComponent<MeshFilter>();
                    if (classe == 23) criados[(csf, co.PathId)] = obj.GetComponent<MeshRenderer>();
                }
                Soma("malhas renderizadas");
            }
            else if (malha != null)
            {
                // A24: MeshFilter sem renderizador também existe no original (colisão, fontes do Combiner)
                obj.AddComponent<MeshFilter>().sharedMesh = malha;
                foreach (object c in A(g["m_Component"]))
                {
                    var p = O(c);
                    if (Convert.ToInt32(p["first"]) != 33) continue;
                    var (csf, co) = loja.Resolve(gsf, p["second"]);
                    if (co != null) criados[(csf, co.PathId)] = obj.GetComponent<MeshFilter>();
                }
                Soma("malhas sem renderizador");
            }
        }

        // SkinnedMeshRenderer (classe 137): malha com pesos e bind poses; ossos da mesma hierarquia.
        // Mesmo método do esqueleto provado no S5 (S5.Cena), agora no conversor geral (Fase 1, passo 4a).
        static readonly Dictionary<(SerializedFile, long), Mesh> malhasComPele = new Dictionary<(SerializedFile, long), Mesh>();
        Component Pele(SerializedFile sf, GameObject obj, Dict d)
        {
            var (msf, mo) = loja.Resolve(sf, d["m_Mesh"]);
            if (mo == null) { Soma("pele sem malha"); return null; }
            if (!malhasComPele.TryGetValue((msf, mo.PathId), out Mesh m))
            {
                Mesh25 m25 = Mesh25.From(loja.Le(msf, mo));
                m = ParaUnity(m25);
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
                m.bindposes = m25.BindPose.Select(f => { var mx = new Matrix4x4(); for (int k = 0; k < 16; k++) mx[k / 4, k % 4] = f[k]; return mx; }).ToArray();
                malhasComPele[(msf, mo.PathId)] = m;
                Origem[m] = loja.NomeDe(msf);
            }
            var smr = obj.AddComponent<SkinnedMeshRenderer>();
            smr.sharedMesh = m;
            smr.sharedMaterials = A(d["m_Materials"]).Select(x => MaterialDe(sf, x)).ToArray();
            smr.bones = A(d["m_Bones"]).Select(b => { var (bsf, bo) = loja.Resolve(sf, b); return bo != null && criados.TryGetValue((bsf, bo.PathId), out var t) ? t as Transform : null; }).ToArray();
            smr.updateWhenOffscreen = true;
            smr.enabled = !d.TryGetValue("m_Enabled", out object e) || Convert.ToBoolean(e);
            Soma("peles com ossos");
            return smr;
        }

        // Animation legada (classe 111) com os clipes salvos; curvas pelo ClipCurves do leitor.
        static readonly Dictionary<(SerializedFile, long), AnimationClip> clipes = new Dictionary<(SerializedFile, long), AnimationClip>();
        AnimationClip ClipeDe(SerializedFile sf, object pptr)
        {
            var (csf, co) = loja.Resolve(sf, pptr);
            if (co == null) return null;
            if (clipes.TryGetValue((csf, co.PathId), out AnimationClip c)) return c;
            Clip25 c25 = Clip25.From(loja.Le(csf, co));
            c = new AnimationClip { legacy = true, name = c25.Name };
            // a mesma ligação (path|propriedade) pode vir mais de uma vez no 2.5, com tempos diferentes. Dois SetCurve na mesma
            // ligação juntam os tempos (o Unity 6 guarda o vetor com tempos comuns): fica só a última, a regra da AuditoriaHash
            // (spike tests/bench/2026-11-19-clipes)
            var curvasT = ClipCurves.Build(c25, true);
            var ultimaT = new Dictionary<string, ScalarCurve>();
            foreach (ScalarCurve sc in curvasT) ultimaT[sc.Path + "|" + sc.Property] = sc;
            foreach (ScalarCurve sc in curvasT)
            {
                if (ultimaT[sc.Path + "|" + sc.Property] != sc) { Soma("curva de transform repetida na mesma ligação (fica a última)"); continue; }
                var keys = new Keyframe[sc.T.Length];
                for (int k = 0; k < keys.Length; k++) keys[k] = new Keyframe(sc.T[k], sc.V[k], sc.In != null ? sc.In[k] : 0f, sc.Out != null ? sc.Out[k] : 0f);
                c.SetCurve(sc.Path, typeof(Transform), sc.Property, new AnimationCurve(keys));
            }
            // curvas de material (m_FloatCurves, classe 21): por renderer, no bloco de propriedades (spike 2026-11-18-spike-curva-material)
            var vistas = new Dictionary<string, Clip25.FloatCurve25>();
            foreach (var f in c25.Floats)
            {
                if (f.T == null || f.T.Length == 0) continue;
                string prop = PropriedadeDeMaterial(f.Attribute);
                if (prop == null) { Soma("curva de material sem equivalente: " + f.Attribute); continue; }
                // "[n]._X" (material n do renderer) vira a ligação do renderer inteiro: fiel só se os índices têm a mesma curva
                string chave = (f.Path ?? "") + "|" + prop;
                if (vistas.TryGetValue(chave, out var primeira))
                {
                    Soma(MesmaCurva(primeira, f) ? "curva por índice de material colapsada: " + prop : "curva por índice de material diferente (perda): " + f.Attribute);
                    continue;
                }
                vistas[chave] = f;
                var keys = new Keyframe[f.T.Length];
                for (int k = 0; k < keys.Length; k++) keys[k] = new Keyframe(f.T[k], f.V[k], f.In != null ? f.In[k] : 0f, f.Out != null ? f.Out[k] : 0f);
                c.SetCurve(f.Path ?? "", typeof(Renderer), prop, new AnimationCurve(keys));
                Soma("curvas de material");
            }
            // sem EnsureQuaternionContinuity: o ClipCurves já alinha o sinal dos quatérnions, e a chamada recalculava as
            // tangentes de 792 das 2007 chaves do clipe stand2 (spike 2026-11-18-spike-tangentes)
            // modo de repetição e taxa de quadros do clipe original (o hash de conteúdo confere os dois)
            c.wrapMode = (WrapMode)c25.WrapMode;
            if (c25.SampleRate > 0f) c.frameRate = c25.SampleRate;
            if (c25.Events.Count > 0)
            {
                // P01/A20: o evento "end" encadeia as animações (AnimationEventHandler); "sound" e "particle" tocam efeitos
                UnityEditor.AnimationUtility.SetAnimationEvents(c, c25.Events
                    .Select(e => new AnimationEvent { time = e.Time, functionName = e.Func, stringParameter = e.Data ?? "" }).ToArray());
                foreach (var _ in c25.Events) Soma("eventos de animação");
            }
            clipes[(csf, co.PathId)] = c;
            Origem[c] = loja.NomeDe(csf);
            Soma("clipes de animação");
            return c;
        }

        static bool MesmaCurva(Clip25.FloatCurve25 a, Clip25.FloatCurve25 b) =>
            a.T.SequenceEqual(b.T) && a.V.SequenceEqual(b.V) && (a.In ?? new float[0]).SequenceEqual(b.In ?? new float[0]) && (a.Out ?? new float[0]).SequenceEqual(b.Out ?? new float[0]);

        // atributo do 2.5 → propriedade de material do Unity 6. null: sem equivalente direto.
        // "[n]._X": material n do renderer; o Unity 6 liga ao renderer inteiro (todos os materiais), e o ClipeDe confere os índices.
        // "_X.rotation": rotação do 2.5 em graus, na propriedade _X_Rot dos shaders traduzidos com rotação (traduz.py).
        public static string PropriedadeDeMaterial(string a)
        {
            if (!string.IsNullOrEmpty(a) && a[0] == '[')
            {
                int f = a.IndexOf("].");
                return f > 1 && int.TryParse(a.Substring(1, f - 1), out _) ? PropriedadeDeMaterial(a.Substring(f + 2)) : null;
            }
            if (string.IsNullOrEmpty(a) || a[0] != '_') return null;
            int i = a.IndexOf('.'); if (i == 0) return null;
            if (i < 0) return "material." + a;   // float (ex.: _FatFactor)
            string nome = a.Substring(0, i), resto = a.Substring(i + 1);
            switch (resto)
            {
                case "rotation": return "material." + nome + "_Rot";
                case "r": case "g": case "b": case "a": return "material." + nome + "." + resto;
                case "scale.x": return "material." + nome + "_ST.x";
                case "scale.y": return "material." + nome + "_ST.y";
                case "offset.x": return "material." + nome + "_ST.z";
                case "offset.y": return "material." + nome + "_ST.w";
            }
            return null;
        }

        Component Animacao(SerializedFile sf, GameObject obj, Dict d)
        {
            var an = obj.AddComponent<Animation>();
            AnimationClip padrao = d.TryGetValue("m_Animation", out object pa) ? ClipeDe(sf, pa) : null;
            if (d.TryGetValue("m_Animations", out object lista))
                foreach (object x in A(lista)) { var c = ClipeDe(sf, x); if (c != null && an.GetClip(c.name) == null) an.AddClip(c, c.name); }
            if (padrao != null) { if (an.GetClip(padrao.name) == null) an.AddClip(padrao, padrao.name); an.clip = padrao; }
            if (d.TryGetValue("m_PlayAutomatically", out object pl)) an.playAutomatically = Convert.ToBoolean(pl);
            if (d.TryGetValue("m_WrapMode", out object wm)) an.wrapMode = (WrapMode)Convert.ToInt32(wm);
            an.cullingType = AnimationCullingType.AlwaysAnimate;
            return an;
        }

        // ---- Partículas legadas (classes 15, 12 e 26) → ParticleSystem (spike 2026-11-17-spike-particulas).
        // Os componentes de compatibilidade com os nomes antigos ficam no mesmo objeto e repassam os comandos.
        static ParticleSystem SistemaDe(GameObject obj)
        {
            var ps = obj.GetComponent<ParticleSystem>();
            if (ps != null) return ps;
            ps = obj.AddComponent<ParticleSystem>();
            var m = ps.main; m.startSpeed = 0f; m.playOnAwake = true; m.loop = true;
            m.scalingMode = ParticleSystemScalingMode.Shape; // escala do objeto só na forma, como no legado (tests/bench/2026-11-19-particulas)
            var em = ps.emission; em.enabled = true;
            var sh = ps.shape; sh.enabled = false;
            return ps;
        }

        static Color Rgba(object v)
        {
            uint u = Convert.ToUInt32(v is Dict dd && dd.TryGetValue("rgba", out object x) ? x : v);
            return new Color32((byte)(u & 0xFF), (byte)((u >> 8) & 0xFF), (byte)((u >> 16) & 0xFF), (byte)((u >> 24) & 0xFF));
        }

        Component Emissor(GameObject obj, Dict d, bool ativo)
        {
            float Fl(string k) => d.TryGetValue(k, out object v) ? F(v) : 0f;
            Vector3 Ve(string k) => d.TryGetValue(k, out object v) ? V3(v) : Vector3.zero;
            bool Bo(string k) => d.TryGetValue(k, out object v) && Convert.ToBoolean(v);
            var ps = SistemaDe(obj);
            var e = obj.AddComponent<ParticleEmitter>();
            e.emit = Bo("m_Emit") && ativo; e.minSize = Fl("minSize"); e.maxSize = Fl("maxSize");
            e.minEnergy = Fl("minEnergy"); e.maxEnergy = Fl("maxEnergy"); e.minEmission = Fl("minEmission"); e.maxEmission = Fl("maxEmission");
            e.worldVelocity = Ve("worldVelocity"); e.localVelocity = Ve("localVelocity"); e.rndVelocity = Ve("rndVelocity");
            e.useWorldSpace = Bo("Simulate in Worldspace?"); e.oneShot = Bo("m_OneShot");
            var m = ps.main;
            m.startLifetime = new ParticleSystem.MinMaxCurve(e.minEnergy, e.maxEnergy);
            m.startSize = new ParticleSystem.MinMaxCurve(e.minSize, e.maxSize);
            m.simulationSpace = e.useWorldSpace ? ParticleSystemSimulationSpace.World : ParticleSystemSimulationSpace.Local;
            m.maxParticles = Mathf.Max(50, Mathf.CeilToInt(e.maxEmission * Mathf.Max(e.maxEnergy, 0.1f)) + 10);
            m.playOnAwake = e.emit;
            var em = ps.emission;
            if (e.oneShot)
            {
                // disparo único: todas as partículas de uma vez
                m.loop = false; m.duration = Mathf.Max(e.maxEnergy, 0.05f);
                em.rateOverTime = 0f;
                em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)Mathf.RoundToInt(e.minEmission), (short)Mathf.RoundToInt(e.maxEmission)) });
            }
            else em.rateOverTime = new ParticleSystem.MinMaxCurve(e.minEmission, e.maxEmission);
            em.enabled = e.emit;
            Vector3 elip = Ve("m_Ellipsoid");
            var sh = ps.shape;
            if (elip != Vector3.zero)
            {
                sh.enabled = true; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 1f; sh.scale = elip;
                sh.radiusThickness = Mathf.Clamp01(1f - Fl("m_MinEmitterRange"));
            }
            Vector3 vel = e.localVelocity != Vector3.zero ? e.localVelocity : e.worldVelocity;
            if (vel != Vector3.zero || e.rndVelocity != Vector3.zero)
            {
                var vol = ps.velocityOverLifetime; vol.enabled = true;
                vol.space = e.localVelocity != Vector3.zero || e.worldVelocity == Vector3.zero ? ParticleSystemSimulationSpace.Local : ParticleSystemSimulationSpace.World;
                vol.x = new ParticleSystem.MinMaxCurve(vel.x - e.rndVelocity.x, vel.x + e.rndVelocity.x);
                vol.y = new ParticleSystem.MinMaxCurve(vel.y - e.rndVelocity.y, vel.y + e.rndVelocity.y);
                vol.z = new ParticleSystem.MinMaxCurve(vel.z - e.rndVelocity.z, vel.z + e.rndVelocity.z);
                if (e.localVelocity != Vector3.zero && e.worldVelocity != Vector3.zero) Soma("partícula: velocidades local e global juntas (local usada)");
            }
            float herda = Fl("emitterVelocityScale");
            if (herda != 0f) { var iv = ps.inheritVelocity; iv.enabled = true; iv.mode = ParticleSystemInheritVelocityMode.Initial; iv.curve = herda; }
            if (Ve("tangentVelocity") != Vector3.zero) Soma("partícula: tangentVelocity sem conversão");
            if (!e.emit) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            Soma("partículas: emissor");
            return e;
        }

        Component Animador(GameObject obj, Dict d)
        {
            Vector3 Ve(string k) => d.TryGetValue(k, out object v) ? V3(v) : Vector3.zero;
            float Fl(string k) => d.TryGetValue(k, out object v) ? F(v) : 0f;
            var ps = SistemaDe(obj);
            var a = obj.AddComponent<ParticleAnimator>();
            a.doesAnimateColor = d.TryGetValue("Does Animate Color?", out object dc) && Convert.ToBoolean(dc);
            for (int i = 0; i < 5; i++) a.colorAnimation[i] = d.TryGetValue($"colorAnimation[{i}]", out object c) ? Rgba(c) : Color.white;
            a.worldRotationAxis = Ve("worldRotationAxis"); a.localRotationAxis = Ve("localRotationAxis");
            a.sizeGrow = Fl("sizeGrow"); a.rndForce = Ve("rndForce"); a.force = Ve("force"); a.damping = Fl("damping");
            a.autodestruct = d.TryGetValue("autodestruct", out object ad) && Convert.ToBoolean(ad);
            if (a.doesAnimateColor)
            {
                var col = ps.colorOverLifetime; col.enabled = true;
                var g = new Gradient();
                g.SetKeys(Enumerable.Range(0, 5).Select(i => new GradientColorKey(a.colorAnimation[i], i / 4f)).ToArray(),
                          Enumerable.Range(0, 5).Select(i => new GradientAlphaKey(a.colorAnimation[i].a, i / 4f)).ToArray());
                col.color = g;
            }
            if (a.sizeGrow != 0f)
            {
                float vida = ps.main.startLifetime.constantMax;
                float fim = Mathf.Max(0f, 1f + a.sizeGrow * vida);
                var sz = ps.sizeOverLifetime; sz.enabled = true;
                sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, fim)));
            }
            if (a.force != Vector3.zero || a.rndForce != Vector3.zero)
            {
                var fo = ps.forceOverLifetime; fo.enabled = true; fo.space = ParticleSystemSimulationSpace.World;
                fo.x = new ParticleSystem.MinMaxCurve(a.force.x - a.rndForce.x, a.force.x + a.rndForce.x);
                fo.y = new ParticleSystem.MinMaxCurve(a.force.y - a.rndForce.y, a.force.y + a.rndForce.y);
                fo.z = new ParticleSystem.MinMaxCurve(a.force.z - a.rndForce.z, a.force.z + a.rndForce.z);
            }
            if (a.damping > 0f && a.damping < 1f)
            {
                var lv = ps.limitVelocityOverLifetime; lv.enabled = true; lv.drag = -Mathf.Log(a.damping); lv.limit = float.MaxValue;
            }
            if (a.worldRotationAxis != Vector3.zero || a.localRotationAxis != Vector3.zero) Soma("partícula: eixo de rotação sem conversão");
            if (a.autodestruct) { var m = ps.main; m.stopAction = ParticleSystemStopAction.Destroy; }
            Soma("partículas: animador");
            return a;
        }

        Component Renderizador(SerializedFile sf, GameObject obj, Dict d, bool ativo)
        {
            float Fl(string k) => d.TryGetValue(k, out object v) ? F(v) : 0f;
            var ps = SistemaDe(obj);
            var psr = obj.GetComponent<ParticleSystemRenderer>();
            var r = obj.AddComponent<ParticleRenderer>();
            r.materials = d.TryGetValue("m_Materials", out object ms) ? A(ms).Select(x => MaterialDe(sf, x)).ToArray() : new Material[0];
            r.lengthScale = Fl("m_LengthScale"); r.velocityScale = Fl("m_VelocityScale"); r.cameraVelocityScale = Fl("m_CameraVelocityScale");
            r.maxParticleSize = Fl("m_MaxParticleSize");
            int modo = d.TryGetValue("m_StretchParticles", out object st) ? Convert.ToInt32(st) : 0;
            psr.renderMode = modo == 3 ? ParticleSystemRenderMode.Stretch : modo == 4 ? ParticleSystemRenderMode.HorizontalBillboard
                           : modo == 5 ? ParticleSystemRenderMode.VerticalBillboard : ParticleSystemRenderMode.Billboard;
            if (modo != 0 && modo != 2 && modo != 3 && modo != 4 && modo != 5) Soma("partícula: modo de render desconhecido " + modo);
            if (modo == 2) psr.sortMode = ParticleSystemSortMode.Distance;
            psr.lengthScale = r.lengthScale; psr.velocityScale = r.velocityScale; psr.cameraVelocityScale = r.cameraVelocityScale;
            if (r.maxParticleSize > 0f) psr.maxParticleSize = r.maxParticleSize;
            if (r.materials.Length > 0) psr.sharedMaterial = r.materials[0];
            psr.enabled = ativo;
            if (d.TryGetValue("UV Animation", out object uv) && uv is Dict u)
            {
                r.uvAnimationXTile = Convert.ToInt32(u["x Tile"]); r.uvAnimationYTile = Convert.ToInt32(u["y Tile"]); r.uvAnimationCycles = F(u["cycles"]);
                if (r.uvAnimationXTile * r.uvAnimationYTile > 1)
                {
                    var ts = ps.textureSheetAnimation; ts.enabled = true;
                    ts.numTilesX = r.uvAnimationXTile; ts.numTilesY = r.uvAnimationYTile; ts.cycleCount = Mathf.Max(1, Mathf.RoundToInt(r.uvAnimationCycles));
                }
            }
            // API própria do Unity do FusionFall (tests/bench/2026-11-19-particulas): o compat repassa cada curva ao ParticleSystem.
            r.widthCurve = CurvaDe(d, "m_WidthCurve"); r.heightCurve = CurvaDe(d, "m_HeightCurve"); r.rotationCurve = CurvaDe(d, "m_RotationCurve");
            if (r.widthCurve.length > 0) Soma("partícula: curva de largura");
            if (r.heightCurve.length > 0) Soma("partícula: curva de altura");
            if (r.rotationCurve.length > 0) Soma("partícula: curva de rotação");
            Soma("partículas: renderizador");
            return r;
        }

        static AnimationCurve CurvaDe(Dict d, string campo)
        {
            if (!d.TryGetValue(campo, out object v) || !(v is Dict c) || !c.TryGetValue("m_Curve", out object ks) || !(ks is object[] lista)) return new AnimationCurve();
            return new AnimationCurve(lista.Select(x => { var q = O(x); return new Keyframe(F(q["time"]), F(q["value"]), F(q["inSlope"]), F(q["outSlope"])); }).ToArray());
        }

        // Componentes nativos do motor usados pela cena inicial e pelos prefabs do jogo.
        Component Nativo(int classe, SerializedFile sf, GameObject obj, Dict d)
        {
            bool Ativo() => !d.TryGetValue("m_Enabled", out object e) || Convert.ToBoolean(e);
            float Fl(string k, float padrao = 0f) => d.TryGetValue(k, out object v) ? F(v) : padrao;
            Color Co(string k) { var c = O(d[k]); return new Color(F(c["r"]), F(c["g"]), F(c["b"]), F(c["a"])); }
            switch (classe)
            {
                case 20:
                {
                    var c = obj.AddComponent<Camera>();
                    int cf = Convert.ToInt32(d["m_ClearFlags"]);
                    c.clearFlags = cf == 1 ? CameraClearFlags.Skybox : cf == 2 ? CameraClearFlags.SolidColor : cf == 3 ? CameraClearFlags.Depth : CameraClearFlags.Nothing;
                    c.backgroundColor = Co("m_BackGroundColor");
                    var vp = O(d["m_NormalizedViewPortRect"]); c.rect = new Rect(F(vp["x"]), F(vp["y"]), F(vp["width"]), F(vp["height"]));
                    c.nearClipPlane = Mathf.Max(0.01f, Fl("near clip plane", 0.3f)); c.farClipPlane = Fl("far clip plane", 1000f);
                    c.fieldOfView = Fl("field of view", 60f); c.orthographic = Convert.ToBoolean(d["orthographic"]); c.orthographicSize = Fl("orthographic size", 5f);
                    c.depth = Fl("m_Depth"); c.cullingMask = unchecked((int)Convert.ToUInt32(O(d["m_CullingMask"])["m_Bits"]));
                    // m_TargetTexture: câmera que desenha numa RenderTexture (holograma do Dexter, sharedassets0#1363).
                    if (d.TryGetValue("m_TargetTexture", out object alvoTx) && alvoTx is Dict alvoD && Convert.ToInt64(alvoD["m_PathID"]) != 0)
                    {
                        c.targetTexture = QualquerTexturaDe(sf, alvoTx) as RenderTexture;
                        Soma(c.targetTexture != null ? "nativo Camera com RenderTexture" : "nativo Camera: alvo não é RenderTexture");
                    }
                    c.enabled = Ativo(); Soma("nativo Camera"); return c;
                }
                case 108:
                {
                    var l = obj.AddComponent<Light>();
                    int t = Convert.ToInt32(d["m_Type"]); l.type = t == 0 ? LightType.Spot : t == 1 ? LightType.Directional : LightType.Point;
                    l.color = Co("m_Color"); l.intensity = Fl("m_Intensity", 1f); l.range = Fl("m_Range", 10f); l.spotAngle = Fl("m_SpotAngle", 30f);
                    l.enabled = Ativo(); Soma("nativo Light"); return l;
                }
                case 82:
                {
                    var a = obj.AddComponent<AudioSource>();
                    a.playOnAwake = d.TryGetValue("m_PlayOnAwake", out object pa) && Convert.ToBoolean(pa);
                    a.volume = Fl("m_Volume", 1f); a.pitch = Fl("m_Pitch", 1f); a.loop = d.TryGetValue("Loop", out object lp) && Convert.ToBoolean(lp);
                    Compat25.SetRolloffFactor(a, Fl("m_RolloffFactor", 0.1f));
                    if (d.ContainsKey("m_MaxVolume")) Compat25.SetMaxVolume(a, Fl("m_MaxVolume", 1f));
                    // O AudioClip do 2.5 não tem flag 3D: o som 3D vem do rolloff da fonte (acima).
                    if (d.TryGetValue("m_audioClip", out object clip)) a.clip = AudioDe(sf, clip);
                    a.enabled = Ativo(); Soma(a.clip != null ? "nativo AudioSource com clipe" : "nativo AudioSource sem clipe"); return a;
                }
                case 81: { var a = obj.AddComponent<AudioListener>(); a.enabled = Ativo(); Soma("nativo AudioListener"); return a; }
                case 143:
                {
                    var c = obj.AddComponent<CharacterController>();
                    c.height = Fl("m_Height", 2f); c.radius = Fl("m_Radius", 0.5f); c.slopeLimit = Fl("m_SlopeLimit", 45f);
                    c.stepOffset = Fl("m_StepOffset", 0.3f); c.skinWidth = Mathf.Max(0.0001f, Fl("m_SkinWidth", 0.08f)); c.minMoveDistance = Fl("m_MinMoveDistance");
                    c.center = V3(d["m_Center"]); Soma("nativo CharacterController"); return c;
                }
                case 54: { var rb = obj.AddComponent<Rigidbody>(); rb.mass = Fl("m_Mass", 1f); rb.isKinematic = d.TryGetValue("m_IsKinematic", out object k) && Convert.ToBoolean(k); rb.useGravity = !d.TryGetValue("m_UseGravity", out object ug) || Convert.ToBoolean(ug); Soma("nativo Rigidbody"); return rb; }
                case 65: { var b = obj.AddComponent<BoxCollider>(); if (d.TryGetValue("m_Size", out object sz)) b.size = V3(sz); if (d.TryGetValue("m_Center", out object ce)) b.center = V3(ce); b.isTrigger = d.TryGetValue("m_IsTrigger", out object it) && Convert.ToBoolean(it); Soma("nativo BoxCollider"); return b; }
                case 64:
                {
                    // MeshCollider (docs/RISCOS-DO-PORTE.md, lacuna 1). PhysX 3 (Unity 5): trigger só convexo.
                    var mc = obj.AddComponent<MeshCollider>();
                    mc.sharedMesh = MalhaDe(sf, d["m_Mesh"]);
                    bool trig = d.TryGetValue("m_IsTrigger", out object it64) && Convert.ToBoolean(it64);
                    mc.convex = (d.TryGetValue("m_Convex", out object cv) && Convert.ToBoolean(cv)) || trig;
                    mc.isTrigger = trig;
                    Soma(trig ? "nativo MeshCollider (trigger, convexo)" : mc.convex ? "nativo MeshCollider convexo" : "nativo MeshCollider");
                    return mc;
                }
                case 135: { var c = obj.AddComponent<SphereCollider>(); c.radius = Fl("m_Radius", 0.5f); if (d.TryGetValue("m_Center", out object ce)) c.center = V3(ce); c.isTrigger = d.TryGetValue("m_IsTrigger", out object it) && Convert.ToBoolean(it); Soma("nativo SphereCollider"); return c; }
                case 136: { var c = obj.AddComponent<CapsuleCollider>(); c.radius = Fl("m_Radius", 0.5f); c.height = Fl("m_Height", 2f); if (d.TryGetValue("m_Center", out object ce)) c.center = V3(ce); c.isTrigger = d.TryGetValue("m_IsTrigger", out object it) && Convert.ToBoolean(it); Soma("nativo CapsuleCollider"); return c; }
                case 131: { var g = obj.AddComponent<GUITexture>(); if (d.TryGetValue("m_Texture", out object tx)) g.texture = TexturaDe(sf, tx); if (d.TryGetValue("m_Color", out _)) g.color = Co("m_Color"); Soma("nativo GUITexture (compat)"); return g; }
                case 132: { var g = obj.AddComponent<GUIText>(); if (d.TryGetValue("m_Text", out object tx)) g.text = tx as string; if (d.TryGetValue("m_Font", out object fo)) g.font = FonteDe(sf, fo); Soma("nativo GUIText (compat)"); return g; }
                case 45:
                {
                    // C01/A16: o cnPlayerCamera usa o Skybox da câmera a cada quadro
                    var sk = obj.AddComponent<Skybox>();
                    if (d.TryGetValue("m_CustomSkybox", out object cm)) sk.material = MaterialDe(sf, cm);
                    sk.enabled = Ativo(); Soma("nativo Skybox"); return sk;
                }
                case 124: { var fl = obj.AddComponent<FlareLayer>(); fl.enabled = Ativo(); Soma("nativo FlareLayer"); return fl; }
                case 92: Soma("GUILayer descartado (não existe no Unity 6)"); return null;
                case 4: case 33: case 23: return null;
                case 15: return Emissor(obj, d, Ativo());
                case 12: return Animador(obj, d);
                case 26: return Renderizador(sf, obj, d, Ativo());
                default: Soma("nativo não convertido: classe " + classe); return null;
            }
        }

        // Critério 3 do S5: liga o componente à classe recompilada e preenche os campos salvos.
        public readonly Dictionary<string, (int componentes, int campos, int preenchidos)> Ligacao = new Dictionary<string, (int, int, int)>();
        public static readonly HashSet<string> camposDoMotor = new HashSet<string> { "m_GameObject", "m_Enabled", "m_Script", "m_Name", "m_ObjectHideFlags" };

        Component LigaScript(SerializedFile sf, GameObject obj, Dict d)
        {
            var (ssf, so) = loja.Resolve(sf, d["m_Script"]);
            string classe = so == null ? "?" : (loja.Le(ssf, so).TryGetValue("m_ClassName", out object c) ? c as string : "?");
            Type tipo = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => a.GetName().Name.StartsWith("Assembly-CSharp"))
                .Select(a => a.GetType(classe ?? "")).FirstOrDefault(t => t != null);
            Ligacao.TryGetValue(classe ?? "?", out var cont);
            if (tipo == null || !typeof(MonoBehaviour).IsAssignableFrom(tipo)) { Ligacao[classe ?? "?"] = (cont.componentes + 1, cont.campos, cont.preenchidos); Soma("script sem classe"); return null; }
            Component comp;
            try { comp = obj.AddComponent(tipo); } catch (Exception) { comp = null; }
            if (comp == null) { Soma("script não anexado"); return null; }
            if (d.TryGetValue("m_Enabled", out object en)) ((Behaviour)comp).enabled = Convert.ToBoolean(en);
            int campos = 0, ok = 0, refs = 0;
            foreach (var kv in d)
            {
                if (camposDoMotor.Contains(kv.Key)) continue;
                campos++;
                var f = tipo.GetField(kv.Key, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                if (f == null) continue;
                if (ReferenciaDeCena(kv.Value, f.FieldType)) { refs++; pendentes.Add((comp, f, kv.Value, sf)); continue; }
                try { object v = Converte(sf, kv.Value, f.FieldType); if (v != null || !f.FieldType.IsValueType) { f.SetValue(comp, v); ok++; } }
                catch (Exception) { }
            }
            Ligacao[classe] = (cont.componentes + 1, cont.campos + campos, cont.preenchidos + ok);
            ReferenciasPendentes += refs;
            Soma("scripts ligados");
            return comp;
        }

        // Segundo passe: referências a objetos (GameObject, Transform, componentes). Alvo ainda não
        // criado (ex.: prefab no sharedassets0) vira uma hierarquia embaixo de um objeto desativado da
        // cena; o Instantiate do jogo copia esse objeto como copiaria um prefab.
        // dono: componente, ScriptableObject ou instância de classe aninhada (ex.: EffectEmitterController.EffectKey).
        readonly List<(object comp, System.Reflection.FieldInfo campo, object valor, SerializedFile sf)> pendentes = new List<(object, System.Reflection.FieldInfo, object, SerializedFile)>();
        GameObject guarda;
        // Hierarquias de outros arquivos que os scripts referenciam (efeitos, modelos); o U04 grava como prefabs.
        public GameObject Guarda => guarda;
        public int RefsLigadas, RefsNulas, RefsSemAlvo, PrefabsCriados;
        public readonly Dictionary<string, int> SemAlvoPorTipo = new Dictionary<string, int>();

        public void ResolvePendentes()
        {
            while (pendentes.Count > 0)
            {
                var lote = pendentes.ToList(); pendentes.Clear();
                foreach (var (comp, campo, valor, sf) in lote)
                {
                    Type alvo = campo.FieldType;
                    if (alvo.IsArray && valor is object[] arr)
                    {
                        Type el = alvo.GetElementType();
                        Array r = Array.CreateInstance(el, arr.Length);
                        for (int i = 0; i < arr.Length; i++) r.SetValue(Objeto(sf, arr[i], el), i);
                        campo.SetValue(comp, r);
                    }
                    else campo.SetValue(comp, Objeto(sf, valor, alvo));
                }
                // os objetos criados agora podem ter novas pendências: o laço continua
            }
        }

        UnityEngine.Object Objeto(SerializedFile sf, object pptr, Type alvo)
        {
            if (!(pptr is Dict d) || Convert.ToInt64(d["m_PathID"]) == 0) { RefsNulas++; return null; }
            var (tsf, to) = loja.Resolve(sf, d);
            if (to == null) { RefsSemAlvo++; Conta(SemAlvoPorTipo, "arquivo ausente"); return null; }
            if (!criados.TryGetValue((tsf, to.PathId), out UnityEngine.Object obj))
            {
                Dict td = loja.Le(tsf, to);
                bool solto = to.ClassId == 114 && (!td.TryGetValue("m_GameObject", out object tg) || Convert.ToInt64(O(tg)["m_PathID"]) == 0);
                if (solto)
                {
                    // MonoBehaviour guardado como asset (Unity 2.5): hospeda num objeto oculto
                    if (guarda == null) { guarda = new GameObject("Prefabs (originais desativados)"); guarda.SetActive(false); }
                    Type tipoSo = TipoDoScript(tsf, td);
                    if (tipoSo != null && typeof(ScriptableObject).IsAssignableFrom(tipoSo))
                    {
                        var so = ScriptableObject.CreateInstance(tipoSo);
                        so.name = td.TryGetValue("m_Name", out object nso) ? nso as string : tipoSo.Name;
                        PreencheCampos(tsf, so, tipoSo, td);
                        criados[(tsf, to.PathId)] = so; Origem[so] = loja.NomeDe(tsf); Soma("ScriptableObject soltos");
                    }
                    else
                    {
                        var host = new GameObject("asset: " + (td.TryGetValue("m_Name", out object nm) ? nm : "?"));
                        host.transform.SetParent(guarda.transform, false);
                        var comp = LigarScripts ? LigaScript(tsf, host, td) : null;
                        if (comp != null) criados[(tsf, to.PathId)] = comp;
                    }
                }
                else CriaHierarquiaDe(tsf, to);
                criados.TryGetValue((tsf, to.PathId), out obj);
            }
            if (obj == null) { RefsSemAlvo++; Conta(SemAlvoPorTipo, "classe " + to.ClassId); return null; }
            if (alvo.IsInstanceOfType(obj)) { RefsLigadas++; return obj; }
            GameObject go = obj is GameObject g ? g : (obj as Component)?.gameObject;
            if (go != null && alvo == typeof(GameObject)) { RefsLigadas++; return go; }
            if (go != null && typeof(Component).IsAssignableFrom(alvo)) { var c = go.GetComponent(alvo); if (c) { RefsLigadas++; return c; } }
            RefsSemAlvo++; Conta(SemAlvoPorTipo, "tipo " + alvo.Name); return null;
        }

        static void Conta(Dictionary<string, int> d, string k) { d.TryGetValue(k, out int n); d[k] = n + 1; }

        // Cria a hierarquia inteira (a partir da raiz) que contém o objeto (arquivo, id).
        void CriaHierarquiaDe(SerializedFile sf, ObjectInfo o)
        {
            Dict d = loja.Le(sf, o);
            ObjectInfo tr = null; SerializedFile trsf = sf;
            if (o.ClassId == 4) tr = o;
            else
            {
                var (gsf, go) = o.ClassId == 1 ? (sf, o) : loja.Resolve(sf, d.TryGetValue("m_GameObject", out object gp) ? gp : null);
                if (go == null) return;
                foreach (object c in A(loja.Le(gsf, go)["m_Component"]))
                {
                    var p = O(c);
                    if (Convert.ToInt32(p["first"]) != 4) continue;
                    (trsf, tr) = loja.Resolve(gsf, p["second"]);
                    break;
                }
            }
            if (tr == null) return;
            while (true)
            {
                var (psf, po) = loja.Resolve(trsf, loja.Le(trsf, tr)["m_Father"]);
                if (po == null) break;
                (trsf, tr) = (psf, po);
            }
            if (criados.ContainsKey((trsf, tr.PathId))) return;
            if (guarda == null) { guarda = new GameObject("Prefabs (originais desativados)"); guarda.SetActive(false); }
            var lista = new List<(SerializedFile, ObjectInfo)>();
            CriaArvore(trsf, tr, guarda.transform, lista);
            foreach (var (tsf, t) in lista) LigaComponentes(tsf, ((Transform)criados[(tsf, t.PathId)]).gameObject, loja.Le(tsf, t));
            PrefabsCriados++;
        }

        public int ReferenciasPendentes;

        // Shader (classe 48): ligado pelo nome declarado no código-fonte original a um shader portado
        // do projeto (Assets/Resources/ShadersPortados e, no passo 5, os demais). Sem porte, fica nulo e contado.
        Shader ShaderDe(SerializedFile sf, object pptr)
        {
            var (ssf, so) = loja.Resolve(sf, pptr);
            if (so == null) { Soma("shader não resolvido"); return null; }
            Dict d = loja.Le(ssf, so);
            string fonte = d.TryGetValue("m_Script", out object sc) ? sc as string ?? "" : "";
            var m = Regex.Match(fonte, "Shader\\s+\"([^\"]+)\"");
            string nome = m.Success ? m.Groups[1].Value : (d.TryGetValue("m_Name", out object n) ? n as string : "?");
            Shader s = Shader.Find(nome);
            Soma(s != null ? "shader portado: " + nome : "shader sem porte: " + nome);
            return s;
        }

        // AudioClip (classe 83): os bytes são Ogg Vorbis (m_Format 5); vira um arquivo .ogg importado.
        public const string PastaAudio = "Assets/Convertido/Audio";
        static readonly Dictionary<(SerializedFile, long), AudioClip> audios = new Dictionary<(SerializedFile, long), AudioClip>();
        public AudioClip AudioDe(SerializedFile sf, object pptr)
        {
            var (asf, ao) = loja.Resolve(sf, pptr);
            if (ao == null) { Soma("áudio não resolvido"); return null; }
            if (audios.TryGetValue((asf, ao.PathId), out AudioClip c)) return c;
            string arq = GravaOgg(asf, ao, $"{PastaAudio}/{loja.NomeDe(asf)}/{ao.PathId}.ogg");
            if (arq == null) return null;
            AssetDatabase.ImportAsset(arq);
            c = AssetDatabase.LoadAssetAtPath<AudioClip>(arq);
            audios[(asf, ao.PathId)] = c;
            Soma("áudios");
            return c;
        }

        // Grava os bytes Ogg de um AudioClip original no caminho do projeto; devolve o caminho ou null.
        public string GravaOgg(SerializedFile sf, ObjectInfo o, string caminho)
        {
            Dict d = loja.Le(sf, o);
            if (Convert.ToInt32(d["m_Format"]) != 5 || !(d["audio data"] is byte[] b) || b.Length < 4 || b[0] != 'O' || b[1] != 'g' || b[2] != 'g' || b[3] != 'S')
            { Soma("áudio fora do formato Ogg"); return null; }
            string disco = Path.Combine(Path.GetDirectoryName(Application.dataPath), caminho);
            Directory.CreateDirectory(Path.GetDirectoryName(disco));
            File.WriteAllBytes(disco, b);
            return caminho;
        }

        // A conversão por caminho grava texturas e áudios como arquivos importados; o cache passa a apontar
        // para o asset importado, e materiais e campos que usam o mesmo objeto original o reaproveitam.
        public static void UsaTextura(SerializedFile sf, long pid, Texture2D t) => texturas[(sf, pid)] = t;

        // E5: a textura nasce no formato original com os bytes originais (mipmaps inclusos), sem descompressão nem
        // recompressão; os códigos de formato do 2.5 (Alpha8, RGB24, RGBA32, ARGB32, DXT1, DXT5...) são os mesmos do Unity 6.
        public static Texture2D TexturaOriginal(Texture25 t25)
        {
            Texture2D t;
            try
            {
                t = new Texture2D(t25.Width, t25.Height, (TextureFormat)t25.Format, t25.MipMap) { name = t25.Name };
                t.LoadRawTextureData(t25.Data);
                t.Apply(false, false);
            }
            catch (Exception)
            {
                // formato que o Unity 6 não aceita (DXT3; DXT com lado fora de múltiplo de 4): cada nível original
                // é decodificado sem perda para RGBA32; os mipmaps são os do original, não regenerados
                var niveis = NiveisDecodificados(t25);
                t = new Texture2D(t25.Width, t25.Height, TextureFormat.RGBA32, niveis.Count > 1) { name = t25.Name };
                for (int l = 0; l < niveis.Count && l < t.mipmapCount; l++) t.SetPixelData(niveis[l], l);
                t.Apply(false, false);
            }
            t.wrapMode = t25.WrapMode == 1 ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
            t.filterMode = (FilterMode)Mathf.Clamp(t25.FilterMode, 0, 2);
            return t;
        }

        // Níveis de mipmap do original, cada um decodificado para RGBA32 (o nível 0 primeiro).
        public static List<byte[]> NiveisDecodificados(Texture25 t25)
        {
            var r = new List<byte[]>();
            int w = t25.Width, h = t25.Height, pos = 0;
            int niveis = t25.MipMap ? (int)Math.Floor(Math.Log(Math.Max(w, h), 2)) + 1 : 1;
            for (int l = 0; l < niveis; l++)
            {
                int lw = Math.Max(1, w >> l), lh = Math.Max(1, h >> l);
                int bytes = TamanhoDoNivel(t25.Format, lw, lh);
                if (bytes <= 0 || pos + bytes > t25.Data.Length) break;
                var fatia = new byte[bytes]; Array.Copy(t25.Data, pos, fatia, 0, bytes); pos += bytes;
                r.Add(OpenFusion.Unity25.TextureDecoder.ToRGBA32(lw, lh, t25.Format, fatia));
            }
            return r;
        }

        static int TamanhoDoNivel(int formato, int w, int h)
        {
            int blocos = Math.Max(1, (w + 3) / 4) * Math.Max(1, (h + 3) / 4);
            switch (formato)
            {
                case 10: return blocos * 8;
                case 11: case 12: return blocos * 16;
                case 1: return w * h;
                case 2: case 7: case 13: return w * h * 2;
                case 3: return w * h * 3;
                case 4: case 5: return w * h * 4;
                default: return -1;
            }
        }

        // Shaders internos do Unity 2.5 ("library/unity default resources"), pelo identificador. Só os certos.
        // 200 = Particles/Additive (medido no Unity 6, que mantém os IDs: unity_builtin_extra 200 = Legacy Shaders/Particles/Additive).
        static readonly Dictionary<long, string> ShadersInternos = new Dictionary<long, string> { [10101] = "GUI/Text Shader", [104] = "RenderFX/Skybox", [200] = "Particles/Additive" };
        // ADR-0002: malha e textura dos recursos padrão do 2.5 ("library/unity default resources") vêm do recurso interno
        // do Unity 6 com o mesmo ID (Plane 10209; texturas de GUI 11001-11026). Medido: mesmos IDs e papéis no Unity 6.
        static Dictionary<long, UnityEngine.Object> recursosPadrao6;
        public static UnityEngine.Object RecursoPadrao(SerializedFile sf, object pptr)
        {
            if (!(pptr is Dict d)) return null;
            int fid = Convert.ToInt32(d["m_FileID"]);
            if (fid <= 0 || fid - 1 >= sf.Externals.Count || !sf.Externals[fid - 1].ToString().ToLowerInvariant().Contains("default resources")) return null;
            if (recursosPadrao6 == null)
            {
                recursosPadrao6 = new Dictionary<long, UnityEngine.Object>();
                foreach (string arq in new[] { "Library/unity default resources", "Resources/unity_builtin_extra" })
                    foreach (UnityEngine.Object o in AssetDatabase.LoadAllAssetsAtPath(arq))
                        if (o != null && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(o, out string _, out long lid) && !recursosPadrao6.ContainsKey(lid))
                            recursosPadrao6[lid] = o;
            }
            return recursosPadrao6.TryGetValue(Convert.ToInt64(d["m_PathID"]), out UnityEngine.Object r) ? r : null;
        }
        public static string NomeInterno(SerializedFile sf, object pptr)
        {
            if (!(pptr is Dict d)) return null;
            int fid = Convert.ToInt32(d["m_FileID"]);
            if (fid <= 0 || fid - 1 >= sf.Externals.Count || !sf.Externals[fid - 1].ToString().ToLowerInvariant().Contains("default resources")) return null;
            return ShadersInternos.TryGetValue(Convert.ToInt64(d["m_PathID"]), out string n) ? n : null;
        }

        // Tudo o que o conversor criou a partir de um objeto original (para o mapa do hash canônico).
        public static IEnumerable<(string tipo, SerializedFile sf, long pid, UnityEngine.Object obj)> Convertidos()
        {
            foreach (var kv in texturas) yield return ("textura", kv.Key.Item1, kv.Key.Item2, kv.Value);
            foreach (var kv in malhas) yield return ("malha", kv.Key.Item1, kv.Key.Item2, kv.Value);
            foreach (var kv in malhasComPele) yield return ("malha", kv.Key.Item1, kv.Key.Item2, kv.Value);
            foreach (var kv in materiais) yield return ("material", kv.Key.Item1, kv.Key.Item2, kv.Value);
            foreach (var kv in audios) yield return ("som", kv.Key.Item1, kv.Key.Item2, kv.Value);
            foreach (var kv in clipes) yield return ("clipe", kv.Key.Item1, kv.Key.Item2, kv.Value);
            foreach (var kv in rendertexturas) yield return ("rendertextura", kv.Key.Item1, kv.Key.Item2, kv.Value);
        }
        public static void UsaAudio(SerializedFile sf, long pid, AudioClip c) => audios[(sf, pid)] = c;
        public Texture2D TexturaPublica(SerializedFile sf, object pptr) => TexturaDe(sf, pptr);

        // Entrada pública para converter um asset pelo PPtr do m_Container (Fase 1, passo 4a).
        public UnityEngine.Object ObjetoDoConteiner(SerializedFile sf, object pptr, Type alvo) =>
            alvo == typeof(Texture2D) ? TexturaDe(sf, pptr) : alvo == typeof(TextAsset) ? TextoDe(sf, pptr) : alvo == typeof(Material) ? MaterialDe(sf, pptr) : Objeto(sf, pptr, alvo);
        public IEnumerable<KeyValuePair<string, int>> Contadores => conta;

        Type TipoDoScript(SerializedFile sf, Dict d)
        {
            var (ssf, so) = loja.Resolve(sf, d["m_Script"]);
            string classe = so == null ? null : (loja.Le(ssf, so).TryGetValue("m_ClassName", out object c) ? c as string : null);
            if (classe == null) return null;
            return AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name.StartsWith("Assembly-CSharp"))
                .Select(a => a.GetType(classe)).FirstOrDefault(t => t != null);
        }

        // Preenche os campos salvos de um objeto (MonoBehaviour ou ScriptableObject); referências de cena vão para o segundo passe.
        void PreencheCampos(SerializedFile sf, UnityEngine.Object alvoObj, Type tipo, Dict d)
        {
            foreach (var kv in d)
            {
                if (camposDoMotor.Contains(kv.Key)) continue;
                var f = tipo.GetField(kv.Key, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                if (f == null) continue;
                if (ReferenciaDeCena(kv.Value, f.FieldType)) { pendentes.Add((alvoObj, f, kv.Value, sf)); continue; }
                try { object v = Converte(sf, kv.Value, f.FieldType); if (v != null || !f.FieldType.IsValueType) f.SetValue(alvoObj, v); }
                catch (Exception) { }
            }
        }

        // Tags do Unity 2.x: 0 Untagged, 1 Respawn, 2 Finish, 3 EditorOnly, 5 MainCamera, 6 Player, 7 GameController; 20000+i = tag i do projeto.
        public static string[] TagsDoProjeto = new string[0];
        static string NomeDaTag(int t)
        {
            switch (t) { case 0: return null; case 1: return "Respawn"; case 2: return "Finish"; case 3: return "EditorOnly"; case 5: return "MainCamera"; case 6: return "Player"; case 7: return "GameController"; }
            int i = t - 20000;
            return i >= 0 && i < TagsDoProjeto.Length ? TagsDoProjeto[i] : null;
        }

        static readonly Dictionary<(SerializedFile, long), UnityEngine.Object> assetsExtras = new Dictionary<(SerializedFile, long), UnityEngine.Object>();

        // Fonte do Unity 2.5: atlas + retângulos de caractere -> Font do Unity 6 (fonte de bitmap).
        Font FonteDe(SerializedFile sf, object pptr)
        {
            var (fsf, fo) = loja.Resolve(sf, pptr);
            if (fo == null) return null;
            if (assetsExtras.TryGetValue((fsf, fo.PathId), out var ja)) return ja as Font;
            Dict d = loja.Le(fsf, fo);
            var f = new Font((string)d["m_Name"]);
            Texture2D atlas = TexturaDe(fsf, d["m_Texture"]);
            f.material = new Material(Shader.Find("GUI/Text Shader")) { name = f.name, mainTexture = atlas };
            var infos = new List<CharacterInfo>();
            foreach (object o in A(d["m_CharacterRects"]))
            {
                var c = O(o); var uv = O(c["uv"]); var vt = O(c["vert"]);
#pragma warning disable 618
                infos.Add(new CharacterInfo { index = Convert.ToInt32(c["index"]),
                    uv = new Rect(F(uv["x"]), F(uv["y"]), F(uv["width"]), F(uv["height"])),
                    vert = new Rect(F(vt["x"]), F(vt["y"]), F(vt["width"]), F(vt["height"])),
                    width = F(c["width"]) });
#pragma warning restore 618
            }
            f.characterInfo = infos.ToArray();
            // C05/C06: o IMGUI do Unity 6 escala o texto por fontSize. O 2.5 desenhava 1:1, sem tamanho gravado;
            // o tamanho passa a ser a distância do topo da linha à linha de base (eixo y do 2.5 cresce para baixo),
            // o mesmo pointSize que o FontesBitmap usa em execução. O espaçamento de linha é o original.
#pragma warning disable 618
            var bases = infos.Where(ci => (ci.index >= 'A' && ci.index <= 'Z' || ci.index >= '0' && ci.index <= '9') && ci.vert.height != 0)
                .Select(ci => Mathf.Min(ci.vert.y, ci.vert.y + ci.vert.height)).ToList();
#pragma warning restore 618
            float linhaDeBase = bases.Count > 0 ? bases.GroupBy(b => b).OrderByDescending(g => g.Count()).First().Key : -12f;
            var sfo = new UnityEditor.SerializedObject(f);
            var pTam = sfo.FindProperty("m_FontSize"); if (pTam != null) pTam.intValue = Mathf.Max(1, Mathf.RoundToInt(-linhaDeBase));
            var pLin = sfo.FindProperty("m_LineSpacing"); if (pLin != null && d.TryGetValue("m_LineSpacing", out object ls)) pLin.floatValue = F(ls);
            var pAsc = sfo.FindProperty("m_Ascent"); if (pAsc != null) pAsc.floatValue = -linhaDeBase;
            sfo.ApplyModifiedPropertiesWithoutUndo();
            assetsExtras[(fsf, fo.PathId)] = f; Origem[f] = loja.NomeDe(fsf); Origem[f.material] = loja.NomeDe(fsf);
            Soma("fontes");
            return f;
        }

        TextAsset TextoDe(SerializedFile sf, object pptr)
        {
            var (tsf, to) = loja.Resolve(sf, pptr);
            if (to == null) return null;
            if (assetsExtras.TryGetValue((tsf, to.PathId), out var ja)) return ja as TextAsset;
            Dict d = loja.Le(tsf, to);
            var t = new TextAsset(d.TryGetValue("m_Script", out object sc) ? sc as string ?? "" : "") { name = (string)d["m_Name"] };
            assetsExtras[(tsf, to.PathId)] = t; Origem[t] = loja.NomeDe(tsf); Soma("textos");
            return t;
        }

        // GUISkin do Unity 2.5 (MonoBehaviour interno do motor) -> GUISkin do Unity 6.
        GUISkin SkinDe(SerializedFile sf, object pptr)
        {
            var (ssf, so) = loja.Resolve(sf, pptr);
            if (so == null) return null;
            if (assetsExtras.TryGetValue((ssf, so.PathId), out var ja)) return ja as GUISkin;
            Dict d = loja.Le(ssf, so);
            var skin = ScriptableObject.CreateInstance<GUISkin>();
            skin.name = (string)d["m_Name"];
            assetsExtras[(ssf, so.PathId)] = skin; Origem[skin] = loja.NomeDe(ssf);
            if (d.TryGetValue("m_Font", out object fo)) skin.font = FonteDe(ssf, fo);
            var mapa = new Dictionary<string, string> { ["m_box"] = "box", ["m_button"] = "button", ["m_toggle"] = "toggle", ["m_label"] = "label",
                ["m_textField"] = "textField", ["m_textArea"] = "textArea", ["m_window"] = "window", ["m_horizontalSlider"] = "horizontalSlider",
                ["m_horizontalSliderThumb"] = "horizontalSliderThumb", ["m_verticalSlider"] = "verticalSlider", ["m_verticalSliderThumb"] = "verticalSliderThumb",
                ["m_horizontalScrollbar"] = "horizontalScrollbar", ["m_horizontalScrollbarThumb"] = "horizontalScrollbarThumb",
                ["m_horizontalScrollbarLeftButton"] = "horizontalScrollbarLeftButton", ["m_horizontalScrollbarRightButton"] = "horizontalScrollbarRightButton",
                ["m_verticalScrollbar"] = "verticalScrollbar", ["m_verticalScrollbarThumb"] = "verticalScrollbarThumb",
                ["m_verticalScrollbarUpButton"] = "verticalScrollbarUpButton", ["m_verticalScrollbarDownButton"] = "verticalScrollbarDownButton", ["m_ScrollView"] = "scrollView" };
            var customs = new List<GUIStyle>();
            foreach (var kv in d)
            {
                if (!(kv.Value is Dict st) || !st.ContainsKey("m_Normal")) continue;
                GUIStyle g = Estilo(ssf, st);
                if (mapa.TryGetValue(kv.Key, out string prop)) typeof(GUISkin).GetProperty(prop).SetValue(skin, g);
                else customs.Add(g);
            }
            // C07: no Unity 2.5 a lista se chama "customStyles" (o nome antigo nunca existiu no arquivo)
            foreach (string chave in new[] { "customStyles", "m_CustomStyles" })
                if (d.TryGetValue(chave, out object cs) && cs is object[] arr) customs.AddRange(arr.OfType<Dict>().Select(st => Estilo(ssf, st)));
            skin.customStyles = customs.ToArray();
            // U11: tamanho de cada estilo = tamanho natural da fonte de bitmap (o Unity zera m_FontSize da fonte)
            foreach (var pr in typeof(GUISkin).GetProperties().Where(x => x.PropertyType == typeof(GUIStyle)))
                AjustaTamanho((GUIStyle)pr.GetValue(skin), skin.font);
            foreach (GUIStyle g in skin.customStyles) AjustaTamanho(g, skin.font);
            Soma("skins");
            return skin;
        }

        static void AjustaTamanho(GUIStyle g, Font daSkin)
        {
            if (g == null || g.fontSize > 0) return;
            int t = TamanhoBitmap(g.font != null ? g.font : daSkin);
            if (t > 0) g.fontSize = t;
        }

        // Tamanho natural de uma fonte de bitmap do 2.5: distância do topo da linha até a linha de base (eixo y
        // cresce para baixo; a linha de base é a base mais comum das maiúsculas e dígitos). Mesma conta do FontesBitmap.
        public static int TamanhoBitmap(Font f)
        {
            if (f == null || f.characterInfo == null || f.characterInfo.Length == 0) return 0;
#pragma warning disable 618
            var bases = f.characterInfo.Where(ci => (ci.index >= 'A' && ci.index <= 'Z' || ci.index >= '0' && ci.index <= '9') && ci.vert.height != 0)
                .Select(ci => Mathf.Min(ci.vert.y, ci.vert.y + ci.vert.height)).ToList();
            float linhaDeBase = bases.Count > 0 ? bases.GroupBy(x => x).OrderByDescending(gr => gr.Count()).First().Key
                                                : f.characterInfo.Select(ci => Mathf.Min(ci.vert.y, ci.vert.y + ci.vert.height)).Max();
#pragma warning restore 618
            return Mathf.Max(1, Mathf.RoundToInt(-linhaDeBase));
        }

        GUIStyle Estilo(SerializedFile sf, Dict st)
        {
            var g = new GUIStyle { name = st.TryGetValue("m_Name", out object n) ? n as string ?? "" : "" };
            void Estado(string k, GUIStyleState e)
            {
                if (!st.TryGetValue(k, out object v) || !(v is Dict s)) return;
                if (s.TryGetValue("m_Background", out object bg)) e.background = TexturaDe(sf, bg);
                if (s.TryGetValue("m_TextColor", out object tc) && tc is Dict c) e.textColor = new Color(F(c["r"]), F(c["g"]), F(c["b"]), F(c["a"]));
            }
            Estado("m_Normal", g.normal); Estado("m_Hover", g.hover); Estado("m_Active", g.active); Estado("m_Focused", g.focused);
            Estado("m_OnNormal", g.onNormal); Estado("m_OnHover", g.onHover); Estado("m_OnActive", g.onActive); Estado("m_OnFocused", g.onFocused);
            RectOffset Ro(string k) { if (!st.TryGetValue(k, out object v) || !(v is Dict r)) return new RectOffset(); return new RectOffset(Convert.ToInt32(r["m_Left"]), Convert.ToInt32(r["m_Right"]), Convert.ToInt32(r["m_Top"]), Convert.ToInt32(r["m_Bottom"])); }
            g.border = Ro("m_Border"); g.padding = Ro("m_Padding"); g.margin = Ro("m_Margin"); g.overflow = Ro("m_Overflow");
            if (st.TryGetValue("m_Font", out object fo)) g.font = FonteDe(sf, fo);
            if (st.TryGetValue("m_ImagePosition", out object ip)) g.imagePosition = (ImagePosition)Convert.ToInt32(ip);
            if (st.TryGetValue("m_Alignment", out object al)) g.alignment = (TextAnchor)Convert.ToInt32(al);
            if (st.TryGetValue("m_WordWrap", out object ww)) g.wordWrap = Convert.ToBoolean(ww);
            if (st.TryGetValue("m_TextClipping", out object tcl)) g.clipping = (TextClipping)Convert.ToInt32(tcl);
            if (st.TryGetValue("m_ContentOffset", out object co)) g.contentOffset = V2(co);
            if (st.TryGetValue("m_FixedWidth", out object fw)) g.fixedWidth = F(fw);
            if (st.TryGetValue("m_FixedHeight", out object fh)) g.fixedHeight = F(fh);
            if (st.TryGetValue("m_StretchWidth", out object sw)) g.stretchWidth = Convert.ToBoolean(sw);
            if (st.TryGetValue("m_StretchHeight", out object sh)) g.stretchHeight = Convert.ToBoolean(sh);
            return g;
        }

        // Referência a objeto da cena (Transform, GameObject, componente), sozinha ou em lista: liga num segundo passe.
        static bool ReferenciaDeCena(object v, Type alvo)
        {
            Type el = alvo.IsArray ? alvo.GetElementType() : alvo;
            bool cena = typeof(Component).IsAssignableFrom(el) || el == typeof(GameObject);
            if (!cena) return false;
            if (v is Dict d) return d.ContainsKey("m_PathID");
            return v is object[];
        }

        object Converte(SerializedFile sf, object v, Type alvo)
        {
            if (v == null) return null;
            if (alvo == typeof(string)) return v as string;
            if (alvo.IsEnum) return Enum.ToObject(alvo, Convert.ToInt32(v));
            if (alvo.IsPrimitive) return Convert.ChangeType(v is byte[] b && b.Length == 1 ? b[0] : v, alvo);
            if (v is Dict dd)
            {
                if (alvo == typeof(Color)) return new Color(F(dd["r"]), F(dd["g"]), F(dd["b"]), F(dd["a"]));
                if (alvo == typeof(Vector2)) return V2(v);
                if (alvo == typeof(Vector3)) return V3(v);
                if (alvo == typeof(Quaternion)) return Q(v);
                if (alvo == typeof(Rect)) return new Rect(F(dd["x"]), F(dd["y"]), F(dd["width"]), F(dd["height"]));
                // Classe serializável aninhada (ex.: CachingManifest.Data, GUILanguageElement, linhas das tabelas):
                // antes virava nulo, e o Unity gravava o item vazio (achado do passo 4a).
                if (!dd.ContainsKey("m_PathID") && !typeof(UnityEngine.Object).IsAssignableFrom(alvo) && !alvo.IsArray && alvo != typeof(string))
                {
                    object inst;
                    try { inst = Activator.CreateInstance(alvo); }
                    catch (Exception) { inst = System.Runtime.Serialization.FormatterServices.GetUninitializedObject(alvo); }
                    foreach (var kv in dd)
                    {
                        var f = alvo.GetField(kv.Key, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                        if (f == null) continue;
                        // Referência a objeto dentro da classe aninhada: entra no segundo passe, como no componente.
                        // Antes ficava nula (os 644 emissores do Effects ligados por EffectKey.particlePrefab).
                        if (!alvo.IsValueType && ReferenciaDeCena(kv.Value, f.FieldType)) { pendentes.Add((inst, f, kv.Value, sf)); Soma("referências em classe aninhada"); continue; }
                        try { object val = Converte(sf, kv.Value, f.FieldType); if (val != null || !f.FieldType.IsValueType) f.SetValue(inst, val); }
                        catch (Exception) { Soma("campo aninhado com erro: " + alvo.Name + "." + kv.Key); }
                    }
                    Soma("classes aninhadas");
                    return inst;
                }
                if (dd.ContainsKey("m_PathID") && typeof(UnityEngine.Object).IsAssignableFrom(alvo))
                {
                    var (osf, oo) = loja.Resolve(sf, dd);
                    if (oo == null) return null;
                    if (alvo == typeof(Texture2D)) return TexturaDe(sf, dd);
                    // Campo Texture pode apontar para RenderTexture (classe 84; ex.: cnDexterShipEventScene.DexterRT).
                    if (alvo == typeof(Texture)) return QualquerTexturaDe(sf, dd);
                    if (alvo == typeof(Material)) return MaterialDe(sf, dd);
                    if (alvo == typeof(Mesh)) return MalhaDe(sf, dd);
                    if (alvo == typeof(Font)) return FonteDe(sf, dd);
                    if (alvo == typeof(GUISkin)) return SkinDe(sf, dd);
                    if (alvo == typeof(TextAsset)) return TextoDe(sf, dd);
                    if (alvo == typeof(Transform) || alvo == typeof(GameObject)) return null; // ligado num segundo passe (fora do S5)
                    // Fase 1, passo 4a: antes estes tipos ficavam nulos sem contagem (ex.: o CachingManifest da cena inicial).
                    if (typeof(ScriptableObject).IsAssignableFrom(alvo)) return Objeto(sf, dd, alvo);
                    if (alvo == typeof(AudioClip)) return AudioDe(sf, dd);
                    if (alvo == typeof(Shader)) return ShaderDe(sf, dd);
                    Soma("campo sem conversão: " + alvo.Name);
                    return null;
                }
            }
            if (alvo.IsArray && v is object[] arr)
            {
                Type el = alvo.GetElementType();
                Array r = Array.CreateInstance(el, arr.Length);
                for (int i = 0; i < arr.Length; i++) r.SetValue(Converte(sf, arr[i], el), i);
                return r;
            }
            if (alvo.IsArray && v is byte[] bytes && alvo.GetElementType() == typeof(byte)) return bytes;
            // bool[] do 2.5 vem como vector<UInt8> (byte[]); antes virava null e a cena gravava lista vazia.
            if (alvo == typeof(bool[]) && v is byte[] bools) return Array.ConvertAll(bools, x => x != 0);
            return null;
        }

        public bool LigarScripts = true;   // o S6a mede só desenho e memória

        Component Script(SerializedFile sf, GameObject obj, Dict d)
        {
            Soma("scripts");
            Component comp = LigarScripts ? LigaScript(sf, obj, d) : null;
            if (d.ContainsKey("fogDepth")) { corDaZona = d; Soma("script de cor da zona"); }
            else if (d.ContainsKey("m_TerrainData"))
            {
                var (tsf, to) = loja.Resolve(sf, d["m_TerrainData"]);
                if (to == null) { Soma("terreno não resolvido"); return comp; }
                Terreno(tsf, Terrain25.From(loja.Le(tsf, to)), obj.transform);
                // Ajustes do componente Terrain original (MonoBehaviour no 2.5): antes ficavam os padrões do Unity 6.
                Terrain ter = obj.GetComponent<Terrain>();
                if (ter != null)
                {
                    float Fd(string k, float p) => d.TryGetValue(k, out object v) ? F(v) : p;
                    ter.basemapDistance = Fd("m_SplatMapDistance", ter.basemapDistance);
                    ter.heightmapPixelError = Fd("m_HeightmapPixelError", ter.heightmapPixelError);
                    ter.detailObjectDistance = Fd("m_DetailObjectDistance", ter.detailObjectDistance);
                    ter.treeDistance = Fd("m_TreeDistance", ter.treeDistance);
                    ter.treeBillboardDistance = Fd("m_TreeBillboardDistance", ter.treeBillboardDistance);
                    ter.treeCrossFadeLength = Fd("m_TreeCrossFadeLength", ter.treeCrossFadeLength);
                    ter.treeMaximumFullLODCount = (int)Fd("m_TreeMaximumFullLODCount", ter.treeMaximumFullLODCount);
                    ter.heightmapMaximumLOD = (int)Fd("m_HeightmapMaximumLOD", ter.heightmapMaximumLOD);
                    Soma("ajustes do terreno copiados");
                }
            }
            return comp;
        }

        public void AplicaCorDaZona()
        {
            if (corDaZona == null) { Relatorio.AppendLine("cor da zona: não encontrada"); return; }
            Color Cor(string k) { var c = O(corDaZona[k]); return new Color(F(c["r"]), F(c["g"]), F(c["b"]), F(c["a"])); }
            // Fórmula do original (cnPlayerCamera, decompilado): neblina = metade zona, metade branco;
            // densidade = max(0,5; fogDepth) × 0,01; o céu recebe a cor da neblina; lightColor vai ao glow.
            Color neblina = Cor("fogColor") * 0.5f + Color.white * 0.5f;
            CorDaLuz = Cor("lightColor") * 0.6f + Color.white * 0.4f;
            CorDoCeu = neblina;
            float prof = F(corDaZona["fogDepth"]);
            RenderSettings.fog = prof > 0f;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = neblina;
            RenderSettings.fogDensity = Mathf.Max(0.5f, prof) * 0.01f;
            Relatorio.AppendLine($"cor da zona: neblina {RenderSettings.fogColor}, densidade {RenderSettings.fogDensity}, glow {CorDaLuz}");
        }

        Mesh MalhaDe(SerializedFile sf, object pptr)
        {
            var (msf, mo) = loja.Resolve(sf, pptr);
            if (mo == null) { if (RecursoPadrao(sf, pptr) is Mesh mp) { Soma("malha dos recursos padrão (Unity 6, mesmo ID)"); return mp; } Soma("malha não resolvida"); return null; }
            if (!malhas.TryGetValue((msf, mo.PathId), out Mesh m))
            {
                try { m = ParaUnity(Mesh25.From(loja.Le(msf, mo))); }
                catch (Exception e) { Soma("malha com erro: " + e.GetType().Name); m = null; }
                malhas[(msf, mo.PathId)] = m;
                if (m != null) Origem[m] = loja.NomeDe(msf);
            }
            return m;
        }

        Material MaterialDe(SerializedFile sf, object pptr)
        {
            var (msf, mo) = loja.Resolve(sf, pptr);
            if (mo == null) { Soma("material não resolvido"); return null; }
            if (materiais.TryGetValue((msf, mo.PathId), out Material mat)) return mat;
            Dict d = loja.Le(msf, mo);
            string shader = NomeDoShader(msf, d["m_Shader"]);
            shaders.Add(shader);
            Texture2D tex = null; Color cor = Color.white; Vector2 escala = Vector2.one, desloc = Vector2.zero;
            var props = O(d["m_SavedProperties"]);
            foreach (object par in A(props["m_TexEnvs"]))
            {
                var p = O(par);
                if (NomeDaPropriedade(p["first"]) != "_MainTex") continue;
                var env = O(p["second"]);
                tex = TexturaDe(msf, env["m_Texture"]);
                escala = V2(env["m_Scale"]); desloc = V2(env["m_Offset"]);
            }
            foreach (object par in A(props["m_Colors"]))
            {
                var p = O(par);
                if (NomeDaPropriedade(p["first"]) != "_Color") continue;
                var c = O(p["second"]); cor = new Color(F(c["r"]), F(c["g"]), F(c["b"]), F(c["a"]));
            }
            // Shader original traduzido (tools/shaders/traduz.py, Assets/ShadersOriginais): mesmo nome do original,
            // com todas as propriedades salvas. Sem tradução instalada, a aproximação legada continua (e é contada).
            Shader original = Shader.Find(NomeNoUnity6(shader));
            if (original != null)
            {
                mat = new Material(original) { name = (string)d["m_Name"] };
                foreach (object par in A(props["m_TexEnvs"]))
                {
                    var p = O(par); string nome = NomeDaPropriedade(p["first"]); var env = O(p["second"]);
                    // o Unity 6 descarta propriedade que o shader não declara (sobra de shader antigo no 2.5)
                    if (nome == null || !mat.HasProperty(nome)) continue;
                    mat.SetTexture(nome, QualquerTexturaDe(msf, env["m_Texture"]));
                    mat.SetTextureScale(nome, V2(env["m_Scale"])); mat.SetTextureOffset(nome, V2(env["m_Offset"]));
                    // rotação do 2.5 (m_Rotation em graus, m_Pivot): só onde o shader traduzido a declara (traduz.py, GIRA e DECLARA)
                    float rot = env.TryGetValue("m_Rotation", out object ro) ? F(ro) : 0f;
                    if (mat.HasProperty(nome + "_Rot"))
                    {
                        mat.SetFloat(nome + "_Rot", rot);
                        Vector2 pv = env.TryGetValue("m_Pivot", out object po) ? V2(po) : new Vector2(0.5f, 0.5f);
                        mat.SetVector(nome + "_Pivot", new Vector4(pv.x, pv.y, 0f, 0f));
                        if (rot != 0f) Soma("rotação de textura gravada");
                    }
                    else if (rot != 0f) Soma("rotação de textura sem propriedade no shader: " + shader + " " + nome);
                }
                foreach (object par in A(props["m_Colors"]))
                {
                    var p = O(par); string nome = NomeDaPropriedade(p["first"]); var c = O(p["second"]);
                    if (nome != null && mat.HasProperty(nome)) mat.SetColor(nome, new Color(F(c["r"]), F(c["g"]), F(c["b"]), F(c["a"])));
                }
                if (props.TryGetValue("m_Floats", out object fl))
                    foreach (object par in A(fl))
                    {
                        var p = O(par); string nome = NomeDaPropriedade(p["first"]);
                        if (nome != null && mat.HasProperty(nome)) mat.SetFloat(nome, F(p["second"]));
                    }
                Soma("materiais com shader original");
            }
            else
            {
                string unity = shader.Contains("Test") ? "Legacy Shaders/Transparent/Cutout/Diffuse"
                             : shader.Contains("blend") || shader.StartsWith("particle") ? "Legacy Shaders/Transparent/Diffuse"
                             : "Legacy Shaders/Diffuse";
                mat = new Material(Shader.Find(unity)) { name = (string)d["m_Name"] + " [" + shader + "]", color = cor };
                if (tex != null) { mat.mainTexture = tex; mat.mainTextureScale = escala; mat.mainTextureOffset = desloc; }
                Soma("material sem shader original: " + shader);
            }
            materiais[(msf, mo.PathId)] = mat;
            Origem[mat] = loja.NomeDe(msf);
            Soma("materiais");
            return mat;
        }

        string NomeDoShader(SerializedFile sf, object pptr)
        {
            var (ssf, so) = loja.Resolve(sf, pptr);
            if (so == null) return NomeInterno(sf, pptr) ?? "?";
            Dict d = loja.Le(ssf, so);
            string script = d.TryGetValue("m_Script", out object s) ? s as string : null;
            Match m = Regex.Match(script ?? "", "Shader\\s+\"([^\"]+)\"");
            return m.Success ? m.Groups[1].Value : (d.TryGetValue("m_Name", out object n) ? n as string : "?");
        }

        static string NomeDaPropriedade(object o) => o is string s ? s : (o is Dict d && d.TryGetValue("name", out object n) ? n as string : null);

        // Nome que o próprio Unity deu, a partir do 5, aos shaders internos do 2.x (mesmo shader, nome novo).
        public static string NomeNoUnity6(string nome)
        {
            if (string.IsNullOrEmpty(nome) || Shader.Find(nome) != null) return nome;
            if (nome == "RenderFX/Skybox") return "Skybox/6 Sided";
            if (nome == "RenderFX/Skybox Cubed") return "Skybox/Cubemap";
            return Shader.Find("Legacy Shaders/" + nome) != null ? "Legacy Shaders/" + nome : nome;
        }

        // Textura de material: Texture2D ou RenderTexture (classe 84, ex.: minimapa).
        static readonly Dictionary<(SerializedFile, long), RenderTexture> rendertexturas = new Dictionary<(SerializedFile, long), RenderTexture>();
        Texture QualquerTexturaDe(SerializedFile sf, object pptr)
        {
            var (tsf, to) = loja.Resolve(sf, pptr);
            if (to == null || to.ClassId != 84) return TexturaDe(sf, pptr);
            if (rendertexturas.TryGetValue((tsf, to.PathId), out RenderTexture rt)) return rt;
            Dict d = loja.Le(tsf, to);
            int w = d.TryGetValue("m_Width", out object ow) ? Convert.ToInt32(ow) : 256, h = d.TryGetValue("m_Height", out object oh) ? Convert.ToInt32(oh) : 256;
            int prof = d.TryGetValue("m_DepthFormat", out object df) && Convert.ToInt32(df) > 0 ? 24 : 0;
            rt = new RenderTexture(w, h, prof) { name = (string)d["m_Name"] };
            rendertexturas[(tsf, to.PathId)] = rt;
            Origem[rt] = loja.NomeDe(tsf);
            Soma("render textures");
            return rt;
        }

        Texture2D TexturaDe(SerializedFile sf, object pptr)
        {
            var (tsf, to) = loja.Resolve(sf, pptr);
            if (to == null) { if (RecursoPadrao(sf, pptr) is Texture2D tp) { Soma("textura dos recursos padrão (Unity 6, mesmo ID)"); return tp; } Soma("textura não resolvida"); return null; }
            if (texturas.TryGetValue((tsf, to.PathId), out Texture2D t)) return t;
            try
            {
                t = TexturaOriginal(Texture25.From(loja.Le(tsf, to)));
                Soma("texturas");
            }
            catch (Exception e) { Soma("textura com erro: " + e.GetType().Name); t = null; }
            texturas[(tsf, to.PathId)] = t;
            if (t != null) Origem[t] = loja.NomeDe(tsf);
            return t;
        }

        void Terreno(SerializedFile sf, Terrain25 t, Transform pai)
        {
            var td = new TerrainData { heightmapResolution = t.Width };
            td.size = new Vector3(t.ScaleX * (t.Width - 1), t.ScaleY, t.ScaleZ * (t.Height - 1));
            var h = new float[t.Height, t.Width];
            for (int x = 0; x < t.Width; x++)
                for (int z = 0; z < t.Height; z++)
                    h[z, x] = t.Heights[x * t.Height + z] / Terrain25.HeightDiv;
            td.SetHeights(0, 0, h);
            Relatorio.AppendLine("externos do arquivo do terreno: " + string.Join(" | ", sf.Externals.Select((e, i) => (i + 1) + "=" + e)));
            foreach (SplatLayer25 s in t.Splats) Relatorio.AppendLine($"  camada -> FileID {s.Texture.FileId} PathID {s.Texture.PathId}");
            var camadas = new List<TerrainLayer>();
            foreach (SplatLayer25 s in t.Splats)
            {
                // A referência é relativa ao arquivo do terreno: TexturaDe resolve a partir de sf.
                Texture2D tex = TexturaDe(sf, PPtr(s.Texture));
                camadas.Add(new TerrainLayer { diffuseTexture = tex, tileSize = new Vector2(s.TileX > 0 ? s.TileX : 15f, s.TileY > 0 ? s.TileY : 15f) });
            }
            td.terrainLayers = camadas.ToArray();
            int res = t.AlphamapResolution;
            if (camadas.Count > 0 && t.AlphaTextures.Count > 0 && res > 0)
            {
                td.alphamapResolution = res;
                // Camada com textura vazia (placeholder 4x4) ou sem textura não pesa.
                bool[] usa = camadas.Select(c => c.diffuseTexture != null && c.diffuseTexture.width > 4).ToArray();
                var px = new byte[t.AlphaTextures.Count][]; var lw = new int[px.Length]; var lh = new int[px.Length];
                for (int a = 0; a < px.Length; a++)
                {
                    var (asf, ao) = loja.Resolve(sf, PPtr(t.AlphaTextures[a]));
                    if (ao == null) continue;
                    Texture25 t25 = Texture25.From(loja.Le(asf, ao));
                    px[a] = t25.ToRGBA32(); lw[a] = t25.Width; lh[a] = t25.Height;
                }
                // Unity 2.5 pintava as camadas em ordem, cada uma por cima da anterior com o próprio alfa
                // (alfas não normalizados). Peso moderno: w_i = a_i * prod(1 - a_j, j > i); w_0 = o que sobra.
                // Regra lida no TerrainBuilder do OpenFusion-Pocket (MIT).
                int nl = camadas.Count;
                var alfa = new float[res, res, nl]; var al = new float[nl];
                for (int y = 0; y < res; y++)
                    for (int x = 0; x < res; x++)
                    {
                        for (int l = 0; l < nl; l++)
                        {
                            int ti = l / 4, ch = l % 4; float v = 0f;
                            if (ti < px.Length && px[ti] != null)   // a camada placeholder também pesa, como no original
                            {
                                int sx = Math.Min(x * lw[ti] / res, lw[ti] - 1), sy = Math.Min(y * lh[ti] / res, lh[ti] - 1);
                                v = px[ti][(sy * lw[ti] + sx) * 4 + ch] / 255f;
                            }
                            al[l] = v;
                        }
                        // Regra medida nos 161 terrenos originais: as camadas de modo 0 somam 1 em todo pixel;
                        // os grupos de 4 camadas de modo 1 são pintados por cima (BlendPass do 2.5: lerp em cadeia
                        // s0→s1→s2→s3, alfa r+g+b+a, Blend SrcAlpha OneMinusSrcAlpha). Peso equivalente no Unity 6:
                        // o grupo de modo 1 cobre s = min(1, r+g+b+a) e o que está por baixo fica com (1 - s).
                        // Antes: regra "cada camada por cima da anterior" do OpenFusion-Pocket, sem modo (tests/bench/2026-11-18-terreno).
                        for (int l = 0; l < nl; l++) alfa[y, x, l] = t.Splats[l].Mode == 0 ? al[l] : 0f;
                        for (int g0 = 0; g0 < nl; g0 += 4)
                        {
                            if (t.Splats[g0].Mode != 1) continue;
                            float A(int k) => g0 + k < nl ? al[g0 + k] : 0f;
                            float r = A(0), g = A(1), b = A(2), a = A(3), s = Math.Min(1f, r + g + b + a);
                            for (int l = 0; l < nl; l++) alfa[y, x, l] *= 1f - s;
                            float[] w = { (1 - g) * (1 - b) * (1 - a), g * (1 - b) * (1 - a), b * (1 - a), a };
                            for (int k = 0; k < 4 && g0 + k < nl; k++) alfa[y, x, g0 + k] += s * w[k];
                        }
                    }
                td.SetAlphamaps(0, 0, alfa);
                Relatorio.AppendLine($"camadas usadas: {usa.Count(u => u)} de {nl}: " + string.Join(", ", camadas.Select(c => c.diffuseTexture ? c.diffuseTexture.name + Media(c.diffuseTexture) : "-")));
            }
            // Grama de detalhe (DetailDatabase do 2.5): antes não era convertida (88 de 161 terrenos têm).
            // Os 1.672 protótipos originais são GrassBillboard sem malha, com no máximo 1 objeto por amostra.
            // Orientação medida no 13_02 (grama quase zero sobre a estrada só com esta ordem): patch i = a*P + b,
            // a = linha (z), b = coluna (x); amostras [z][x] dentro do patch (tests/bench/2026-11-18-terreno).
            if (t.DetailProtos.Count > 0 && t.DetailPatchCount > 0 && t.DetailLayerIndices != null)
            {
                int P = t.DetailPatchCount, S = t.DetailPatchSamples, dres = P * S;
                Color Cor4(float[] c) => new Color(c[0], c[1], c[2], c[3]);
                td.SetDetailScatterMode(DetailScatterMode.InstanceCountMode);
                td.SetDetailResolution(dres, Math.Min(128, Math.Max(8, S)));
                td.detailPrototypes = t.DetailProtos.Select(p => new DetailPrototype
                {
                    prototypeTexture = TexturaDe(sf, PPtr(p.Texture)), usePrototypeMesh = false,
                    minWidth = p.MinW, maxWidth = p.MaxW, minHeight = p.MinH, maxHeight = p.MaxH, noiseSpread = p.Noise,
                    healthyColor = Cor4(p.Healthy), dryColor = Cor4(p.Dry),
                    renderMode = p.RenderMode == 1 ? DetailRenderMode.VertexLit : p.RenderMode == 2 ? DetailRenderMode.Grass : DetailRenderMode.GrassBillboard,
                }).ToArray();
                var camadasDet = new int[t.DetailProtos.Count][,];
                for (int k = 0; k < camadasDet.Length; k++) camadasDet[k] = new int[dres, dres];
                long objetos = 0;
                for (int i = 0; i < t.DetailLayerIndices.Length; i++)
                {
                    byte[] li = t.DetailLayerIndices[i], n = t.DetailCounts[i];
                    if (li == null || li.Length == 0 || n == null) continue;
                    int a = i / P, b = i % P;
                    for (int slot = 0; slot < li.Length; slot++)
                    {
                        int proto = li[slot]; if (proto >= camadasDet.Length) continue;
                        for (int s1 = 0; s1 < S; s1++)
                            for (int s2 = 0; s2 < S; s2++)
                            {
                                int v = n[slot * S * S + s1 * S + s2];
                                if (v == 0) continue;
                                camadasDet[proto][a * S + s1, b * S + s2] += v; objetos += v;
                            }
                    }
                }
                for (int k = 0; k < camadasDet.Length; k++) td.SetDetailLayer(0, 0, k, camadasDet[k]);
                td.wavingGrassTint = Cor4(t.WavingTint); td.wavingGrassStrength = t.WavingStrength;
                td.wavingGrassAmount = t.WavingAmount; td.wavingGrassSpeed = t.WavingSpeed;
                Relatorio.AppendLine($"grama de detalhe: {t.DetailProtos.Count} protótipos, {objetos} objetos, resolução {dres}");
                Soma("terrenos com grama de detalhe");
            }
            // No original o terreno é um componente do próprio objeto; MapAttributeTable e TerrainDetailManager
            // pedem GetComponent(typeof(Terrain)) nesse objeto (antes: objeto filho novo, NRE no OnEnable).
            Terrain ter = pai.gameObject.AddComponent<Terrain>();
            ter.terrainData = td;
            pai.gameObject.AddComponent<TerrainCollider>().terrainData = td;
            // O shader padrão lê o alfa da textura como brilho especular; as texturas de 2010
            // guardam outra coisa no alfa. O difuso legado ignora o alfa, como o Unity 2.5.
            // U13: o shader de terreno ORIGINAL (traduzido do ARB do 2.5): 4 camadas por passe pela textura de
            // controle, multiplicadas pela luz pré-calculada do terreno (_LightMap). Antes: Nature/Terrain/Diffuse
            // do Unity 6, sem lightmap (substituição: terreno escuro e ruas apagadas).
            var matTerreno = new Material(Shader.Find("Hidden/TerrainEngine/Splatmap/Lightmap-FirstPass") ?? Shader.Find("Nature/Terrain/Diffuse"));
            Texture2D lm = TexturaDe(sf, PPtr(t.Lightmap));
            if (lm != null) { matTerreno.SetTexture("_LightMap", lm); Relatorio.AppendLine($"lightmap do terreno: {lm.name} {lm.width}x{lm.height}"); }
            else Soma("terreno sem lightmap");
            ter.materialTemplate = matTerreno;
            Origem[matTerreno] = loja.NomeDe(sf);
            terrenos.Add(ter);
            Soma("terrenos");
            Relatorio.AppendLine($"terreno: {t.Name} {t.Width}x{t.Height}, escala ({t.ScaleX}, {t.ScaleY}, {t.ScaleZ}), camadas {camadas.Count}, alfa {t.AlphaTextures.Count}");
        }

        public float AlturaDoChao(Vector3 p)
        {
            foreach (Terrain t in terrenos)
            {
                Vector3 l = p - t.transform.position;
                if (l.x >= 0 && l.z >= 0 && l.x <= t.terrainData.size.x && l.z <= t.terrainData.size.z) return t.SampleHeight(p) + t.transform.position.y;
            }
            return p.y;
        }

        static string Media(Texture2D t)
        {
            Color32[] px = t.GetPixels32(); long r = 0, g = 0, b = 0;
            foreach (Color32 c in px) { r += c.r; g += c.g; b += c.b; }
            return $"(média {r / px.Length},{g / px.Length},{b / px.Length})";
        }

        static Dict PPtr(PPtr25 p) => new Dict { ["m_FileID"] = p.FileId, ["m_PathID"] = p.PathId };
        static float F(object o) => Convert.ToSingle(o);
        static Vector2 V2(object o) { var d = O(o); return new Vector2(F(d["x"]), F(d["y"])); }
        static Vector3 V3(object o) { var d = O(o); return new Vector3(F(d["x"]), F(d["y"]), F(d["z"])); }
        static bool MesmosBits(Quaternion a, Quaternion b) =>
            BitConverter.SingleToInt32Bits(a.x) == BitConverter.SingleToInt32Bits(b.x) && BitConverter.SingleToInt32Bits(a.y) == BitConverter.SingleToInt32Bits(b.y) &&
            BitConverter.SingleToInt32Bits(a.z) == BitConverter.SingleToInt32Bits(b.z) && BitConverter.SingleToInt32Bits(a.w) == BitConverter.SingleToInt32Bits(b.w);
        static Quaternion Q(object o) { var d = O(o); return new Quaternion(F(d["x"]), F(d["y"]), F(d["z"]), F(d["w"])); }
    }
}
