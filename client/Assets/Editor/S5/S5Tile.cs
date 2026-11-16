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
        public static void LimpaCaches() { malhas.Clear(); materiais.Clear(); texturas.Clear(); Origem.Clear(); }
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
            foreach (ObjectInfo t in trs)
            {
                Dict d = loja.Le(sf, t);
                if (Convert.ToInt64(O(d["m_Father"])["m_PathID"]) == 0) CriaArvore(sf, t, raiz.transform);
            }
            foreach (var kv in transforms) LigaComponentes(sf, kv.Value.gameObject, loja.Le(sf, sf.Objects.First(o => o.PathId == kv.Key)));
            Relatorio.AppendLine($"cena: {interno}; transforms: {trs.Count}; raízes: {raiz.transform.childCount}");
            foreach (var kv in conta.OrderBy(k => k.Key)) Relatorio.AppendLine($"{kv.Key}: {kv.Value}");
            Relatorio.AppendLine("shaders: " + string.Join(", ", shaders.OrderBy(s => s)));
            Relatorio.AppendLine($"ligação de scripts (classe: componentes, campos salvos, campos preenchidos); referências de cena pendentes: {ReferenciasPendentes}");
            foreach (var kv in Ligacao.OrderByDescending(k => k.Value.componentes)) Relatorio.AppendLine($"  {kv.Key}: {kv.Value.componentes}, {kv.Value.campos}, {kv.Value.preenchidos}");
            Relatorio.AppendLine($"tipos emprestados: {loja.Emprestados}; scripts sem doador: {loja.ScriptsSemDoador}");
            Relatorio.AppendLine("arquivos externos faltando: " + (loja.Faltando.Count == 0 ? "nenhum" : string.Join(", ", loja.Faltando)));
            return raiz;
        }

        void CriaArvore(SerializedFile sf, ObjectInfo t, Transform pai)
        {
            Dict d = loja.Le(sf, t);
            var (gsf, go) = loja.Resolve(sf, d["m_GameObject"]);
            Dict g = loja.Le(gsf, go);
            var obj = new GameObject((string)g["m_Name"]);
            obj.SetActive(Convert.ToBoolean(g["m_IsActive"]));
            obj.transform.SetParent(pai, false);
            obj.transform.localPosition = V3(d["m_LocalPosition"]);
            obj.transform.localRotation = Q(d["m_LocalRotation"]);
            obj.transform.localScale = V3(d["m_LocalScale"]);
            transforms[t.PathId] = obj.transform;
            foreach (object f in A(d["m_Children"]))
            {
                var (fsf, fo) = loja.Resolve(sf, f);
                if (fo != null) CriaArvore(fsf, fo, obj.transform);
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
                    case 114: Script(csf, obj, d); break;
                }
            }
            if (malha != null && temRenderer)
            {
                obj.AddComponent<MeshFilter>().sharedMesh = malha;
                obj.AddComponent<MeshRenderer>().sharedMaterials = mats;
                Soma("malhas renderizadas");
            }
        }

        // Critério 3 do S5: liga o componente à classe recompilada e preenche os campos salvos.
        public readonly Dictionary<string, (int componentes, int campos, int preenchidos)> Ligacao = new Dictionary<string, (int, int, int)>();
        static readonly HashSet<string> camposDoMotor = new HashSet<string> { "m_GameObject", "m_Enabled", "m_Script", "m_Name", "m_ObjectHideFlags" };

        void LigaScript(SerializedFile sf, GameObject obj, Dict d)
        {
            var (ssf, so) = loja.Resolve(sf, d["m_Script"]);
            string classe = so == null ? "?" : (loja.Le(ssf, so).TryGetValue("m_ClassName", out object c) ? c as string : "?");
            Type tipo = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => a.GetName().Name.StartsWith("Assembly-CSharp"))
                .Select(a => a.GetType(classe ?? "")).FirstOrDefault(t => t != null);
            Ligacao.TryGetValue(classe ?? "?", out var cont);
            if (tipo == null || !typeof(MonoBehaviour).IsAssignableFrom(tipo)) { Ligacao[classe ?? "?"] = (cont.componentes + 1, cont.campos, cont.preenchidos); Soma("script sem classe"); return; }
            Component comp;
            try { comp = obj.AddComponent(tipo); } catch (Exception) { comp = null; }
            if (comp == null) { Soma("script não anexado"); return; }
            if (d.TryGetValue("m_Enabled", out object en)) ((Behaviour)comp).enabled = Convert.ToBoolean(en);
            int campos = 0, ok = 0, refs = 0;
            foreach (var kv in d)
            {
                if (camposDoMotor.Contains(kv.Key)) continue;
                campos++;
                var f = tipo.GetField(kv.Key, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                if (f == null) continue;
                if (ReferenciaDeCena(kv.Value, f.FieldType)) { refs++; continue; }
                try { object v = Converte(sf, kv.Value, f.FieldType); if (v != null || !f.FieldType.IsValueType) { f.SetValue(comp, v); ok++; } }
                catch (Exception) { }
            }
            Ligacao[classe] = (cont.componentes + 1, cont.campos + campos, cont.preenchidos + ok);
            ReferenciasPendentes += refs;
            Soma("scripts ligados");
        }

        public int ReferenciasPendentes;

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
                if (dd.ContainsKey("m_PathID") && typeof(UnityEngine.Object).IsAssignableFrom(alvo))
                {
                    var (osf, oo) = loja.Resolve(sf, dd);
                    if (oo == null) return null;
                    if (alvo == typeof(Texture2D) || alvo == typeof(Texture)) return TexturaDe(sf, dd);
                    if (alvo == typeof(Material)) return MaterialDe(sf, dd);
                    if (alvo == typeof(Mesh)) return MalhaDe(sf, dd);
                    if (alvo == typeof(Transform) || alvo == typeof(GameObject)) return null; // ligado num segundo passe (fora do S5)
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
            return null;
        }

        public bool LigarScripts = true;   // o S6a mede só desenho e memória

        void Script(SerializedFile sf, GameObject obj, Dict d)
        {
            Soma("scripts");
            if (LigarScripts) LigaScript(sf, obj, d);
            if (d.ContainsKey("fogDepth")) { corDaZona = d; Soma("script de cor da zona"); }
            else if (d.ContainsKey("m_TerrainData"))
            {
                var (tsf, to) = loja.Resolve(sf, d["m_TerrainData"]);
                if (to == null) { Soma("terreno não resolvido"); return; }
                Terreno(tsf, Terrain25.From(loja.Le(tsf, to)), obj.transform);
            }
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
            if (mo == null) { Soma("malha não resolvida"); return null; }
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
            // Aproximação de pré-visualização: o porte fiel das 21 famílias é a Fase 1.
            string unity = shader.Contains("Test") ? "Legacy Shaders/Transparent/Cutout/Diffuse"
                         : shader.Contains("blend") || shader.StartsWith("particle") ? "Legacy Shaders/Transparent/Diffuse"
                         : "Legacy Shaders/Diffuse";
            mat = new Material(Shader.Find(unity)) { name = (string)d["m_Name"] + " [" + shader + "]", color = cor };
            if (tex != null) { mat.mainTexture = tex; mat.mainTextureScale = escala; mat.mainTextureOffset = desloc; }
            materiais[(msf, mo.PathId)] = mat;
            Origem[mat] = loja.NomeDe(msf);
            Soma("materiais");
            return mat;
        }

        string NomeDoShader(SerializedFile sf, object pptr)
        {
            var (ssf, so) = loja.Resolve(sf, pptr);
            if (so == null) return "?";
            Dict d = loja.Le(ssf, so);
            string script = d.TryGetValue("m_Script", out object s) ? s as string : null;
            Match m = Regex.Match(script ?? "", "Shader\\s+\"([^\"]+)\"");
            return m.Success ? m.Groups[1].Value : (d.TryGetValue("m_Name", out object n) ? n as string : "?");
        }

        static string NomeDaPropriedade(object o) => o is string s ? s : (o is Dict d && d.TryGetValue("name", out object n) ? n as string : null);

        Texture2D TexturaDe(SerializedFile sf, object pptr)
        {
            var (tsf, to) = loja.Resolve(sf, pptr);
            if (to == null) { Soma("textura não resolvida"); return null; }
            if (texturas.TryGetValue((tsf, to.PathId), out Texture2D t)) return t;
            try
            {
                Texture25 t25 = Texture25.From(loja.Le(tsf, to));
                t = new Texture2D(t25.Width, t25.Height, TextureFormat.RGBA32, true) { name = t25.Name + "#f" + t25.Format };
                t.SetPixelData(t25.ToRGBA32(), 0);
                t.Apply(true);
                t.wrapMode = t25.WrapMode == 1 ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
                t.filterMode = FilterMode.Bilinear;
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
                            if (usa[l] && ti < px.Length && px[ti] != null)
                            {
                                int sx = Math.Min(x * lw[ti] / res, lw[ti] - 1), sy = Math.Min(y * lh[ti] / res, lh[ti] - 1);
                                v = px[ti][(sy * lw[ti] + sx) * 4 + ch] / 255f;
                            }
                            al[l] = v;
                        }
                        float sobra = 1f;
                        for (int l = nl - 1; l >= 1; l--) { alfa[y, x, l] = al[l] * sobra; sobra *= 1f - al[l]; }
                        alfa[y, x, 0] = sobra;
                    }
                td.SetAlphamaps(0, 0, alfa);
                Relatorio.AppendLine($"camadas usadas: {usa.Count(u => u)} de {nl}: " + string.Join(", ", camadas.Select(c => c.diffuseTexture ? c.diffuseTexture.name + Media(c.diffuseTexture) : "-")));
            }
            GameObject go = Terrain.CreateTerrainGameObject(td);
            go.transform.SetParent(pai, false);
            Terrain ter = go.GetComponent<Terrain>();
            // O shader padrão lê o alfa da textura como brilho especular; as texturas de 2010
            // guardam outra coisa no alfa. O difuso legado ignora o alfa, como o Unity 2.5.
            string modo = Environment.GetEnvironmentVariable("S5_TERRENO") ?? "difuso";
            if (modo != "padrao") ter.materialTemplate = new Material(Shader.Find("Nature/Terrain/Diffuse"));
            // Lightmap do terreno do Unity 2.x. Pelo caminho de lightmap do Unity ele estoura (codificação de alta\n            // faixa no alvo WebGL). Fica para o shader de terreno próprio da Fase 1; modo "difuso+lightmap" só para teste.
            Texture2D lm = (modo == "difuso+lightmap") ? TexturaDe(sf, PPtr(t.Lightmap)) : null;
            if (lm != null)
            {
                var lista = LightmapSettings.lightmaps.ToList();
                lista.Add(new LightmapData { lightmapColor = lm });
                LightmapSettings.lightmaps = lista.ToArray();
                ter.lightmapIndex = lista.Count - 1;
                ter.lightmapScaleOffset = new Vector4(1f, 1f, 0f, 0f);
                Relatorio.AppendLine($"lightmap do terreno: {lm.name} {lm.width}x{lm.height}");
            }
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
        static Quaternion Q(object o) { var d = O(o); return new Quaternion(F(d["x"]), F(d["y"]), F(d["z"]), F(d["w"])); }
    }
}
