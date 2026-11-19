// Fase 1: converte todos os tiles com descrição de tipos em prefabs nativos (ADR-0001), sem
// duplicatas, e gera os AssetBundles para WebGL.
//   Unity -batchmode -projectPath client -executeMethod ConverteMundo.Converte -quit
//   Unity -batchmode -projectPath client -executeMethod ConverteMundo.GeraBundles -quit
// Variável S5_TILES (opcional): lista de tiles separada por vírgula, para converter só uma parte.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ConverteMundo
{
    const string Pasta = "Assets/Convertido";
    const string PastaRecursos = "Assets/Convertido/Recursos";
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));

    // Tiles com descrição de tipos: os 32 de Map_16_12 a Map_23_15 dependem de bundles ausentes da versão.
    public static List<string> Tiles()
    {
        var env = Environment.GetEnvironmentVariable("S5_TILES");
        if (!string.IsNullOrEmpty(env)) return env.Split(',').Select(t => t.Trim()).ToList();
        return Directory.GetFiles(Path.Combine(Raiz, "game-assets/beta-20100104"), "Map_*.unity3d")
            .Select(Path.GetFileNameWithoutExtension)
            .Where(t => { var p = t.Split('_'); int x = int.Parse(p[1]), y = int.Parse(p[2]); return !(x >= 16 && x <= 23 && y >= 12 && y <= 15); })
            .OrderBy(t => t).ToList();
    }

    public static void Converte()
    {
        int codigo = 0;
        try
        {
            // Regra 2 do contrato: conversão parcial apaga contêineres compartilhados (A01).
            if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("S5_TILES")))
                throw new InvalidOperationException("S5_TILES definido: conversão parcial de tiles proibida (CONTRATO, regra 2)");
            ConverteTiles(Tiles(), Path.Combine(Raiz, "tests/bench/2026-11-16-f1-mundo-em-bundles"));
        }
        catch (Exception e) { Debug.LogError("[F1] falhou: " + e); codigo = 1; }
        EditorApplication.Exit(codigo);
    }

    // Converte os tiles e grava o relatório em pastaRelatorio (o comando único passa a pasta da rodada).
    internal static void ConverteTiles(List<string> tiles, string pastaRelatorio)
    {
        var rel = new StringBuilder("tile\tobjetos\tmalhas_novas\tmateriais_novos\ttexturas_novas\tterrenos\tsegundos\n");
        var indice = new StringBuilder("[\n");
        int totalTex = 0, somaPorTile = 0;
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Convertido/Recursos"));
            S5.Mundo.LimpaCaches();
            jaSalvos.Clear();
            partes.Clear();
            ExternosGravados = ReferenciasTrocadas = ReferenciasSemPrefab = 0;
            AssetDatabase.DeleteAsset(PastaExternos);   // rodada completa: os prefabs externos nascem de novo
            var loja = new S5.Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
            // etiquetas e camadas do original antes dos tiles (antes só a fase de bundles as configurava: os tiles saíam sem etiqueta)
            ConfiguraTagsECamadas(loja);
            bool primeiro = true;
            foreach (string tile in tiles)
            {
                float t0 = Time.realtimeSinceStartup;
                // U04: scripts ligados, com as referências resolvidas num segundo passe
                var mundo = new S5.Mundo(loja) { LigarScripts = true };
                GameObject raiz = mundo.InstanciaCena("buildplayer-" + tile.ToLowerInvariant());
                mundo.ResolvePendentes();
                raiz.name = tile;
                var (objs, m, ma, tx, te, usadas) = Salva(raiz, tile, mundo);
                if (mundo.Guarda != null) UnityEngine.Object.DestroyImmediate(mundo.Guarda);
                Bounds b = Limites(raiz);
                totalTex += tx; somaPorTile += usadas;
                UnityEngine.Object.DestroyImmediate(raiz);
                rel.Append($"{tile}\t{objs}\t{m}\t{ma}\t{tx}\t{te}\t{Time.realtimeSinceStartup - t0:0.0}\n");
                indice.Append(primeiro ? "" : ",\n").Append(string.Format(CultureInfo.InvariantCulture,
                    "  {{\"tile\":\"{0}\",\"bundle\":\"tile/{1}\",\"cx\":{2:0.##},\"cy\":{3:0.##},\"cz\":{4:0.##},\"sx\":{5:0.##},\"sy\":{6:0.##},\"sz\":{7:0.##}}}",
                    tile, tile.ToLowerInvariant(), b.center.x, b.center.y, b.center.z, b.size.x, b.size.y, b.size.z));
                primeiro = false;
                if ((tiles.IndexOf(tile) + 1) % 10 == 0) { AssetDatabase.SaveAssets(); Debug.Log($"[F1] {tiles.IndexOf(tile) + 1}/{tiles.Count} tiles"); }
            }
            indice.Append("\n]\n");
            AssetDatabase.SaveAssets();
            File.WriteAllText(Path.Combine(Application.dataPath, "Convertido/indice-tiles.json"), indice.ToString());
            AuditoriaHash.GravaMapa(loja, "tiles");
            // B31: versão do conversor que gerou estes prefabs (a auditoria compara com o código atual)
            File.WriteAllText(VersaoConversor.Arquivo, VersaoConversor.Atual() + "\t" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n");
            string pasta = pastaRelatorio;
            Directory.CreateDirectory(pasta);
            File.WriteAllText(Path.Combine(pasta, "conversao.tsv"), rel.ToString());
            File.WriteAllText(Path.Combine(pasta, "deduplicacao.txt"),
                $"tiles: {tiles.Count}\ntexturas únicas gravadas: {totalTex}\nsoma das texturas usadas por tile (com repetição): {somaPorTile}\n");
            Debug.Log($"[F1] conversão: {tiles.Count} tiles; texturas únicas {totalTex}; usadas por tile (soma) {somaPorTile}");
            File.AppendAllText(Path.Combine(pasta, "deduplicacao.txt"),
                $"prefabs externos (U04): {ExternosGravados}; referências trocadas para o prefab: {ReferenciasTrocadas}; sem prefab: {ReferenciasSemPrefab}\n");
        }
    }

    static Bounds Limites(GameObject raiz)
    {
        Bounds b = new Bounds(); bool primeiro = true;
        foreach (Renderer r in raiz.GetComponentsInChildren<Renderer>(true))
        {
            if (r.bounds.size.magnitude > 5000f) continue;
            if (primeiro) { b = r.bounds; primeiro = false; } else b.Encapsulate(r.bounds);
        }
        foreach (Terrain t in raiz.GetComponentsInChildren<Terrain>(true))
        {
            var tb = new Bounds(t.transform.position + t.terrainData.size / 2f, t.terrainData.size);
            if (primeiro) { b = tb; primeiro = false; } else b.Encapsulate(tb);
        }
        return b;
    }

    static readonly Dictionary<string, ConteinerDeTile> conteineres = new Dictionary<string, ConteinerDeTile>();
    static readonly HashSet<UnityEngine.Object> jaSalvos = new HashSet<UnityEngine.Object>();

    // Contêiner em partes de 64 objetos: no Unity 6, carregar um asset carrega a lista de pré-carga do
    // ARQUIVO inteiro de que ele depende; um contêiner com dezenas de milhares de objetos travava a página
    // 67 s (perfil em tests/bench/2026-11-17-travada). As partes do mesmo arquivo de origem vão para um bundle só.
    internal const int ObjetosPorParte = 64;
    static readonly Dictionary<string, (int parte, int n)> partes = new Dictionary<string, (int, int)>();
    static string Conteiner(string nome, string pasta)
    {
        string chave = pasta + "/" + nome;
        partes.TryGetValue(chave, out var p);
        if (p.n >= ObjetosPorParte) { p.parte++; p.n = 0; }
        p.n++; partes[chave] = p;
        string caminho = $"{pasta}/{nome}__p{p.parte}.asset";
        if (!conteineres.ContainsKey(caminho))
        {
            AssetDatabase.DeleteAsset(caminho);
            var c = ScriptableObject.CreateInstance<ConteinerDeTile>();
            AssetDatabase.CreateAsset(c, caminho);
            conteineres[caminho] = c;
        }
        return caminho;
    }

    // Malha, material e textura vão para o contêiner do arquivo de origem; terreno e prefab, para o do tile.
    static (int, int, int, int, int, int) Salva(GameObject raiz, string tile, S5.Mundo mundo)
    {
        var malhas = new HashSet<Mesh>(); var mats = new HashSet<Material>(); var texs = new HashSet<Texture2D>();
        foreach (MeshFilter f in raiz.GetComponentsInChildren<MeshFilter>(true)) if (f.sharedMesh) malhas.Add(f.sharedMesh);
        foreach (Renderer r in raiz.GetComponentsInChildren<Renderer>(true)) foreach (Material m in r.sharedMaterials) if (m) mats.Add(m);
        foreach (Material m in mats) if (m.mainTexture is Texture2D t) texs.Add(t);
        string doTile = Conteiner(tile, Pasta);
        int terrenos = 0;
        foreach (Terrain ter in raiz.GetComponentsInChildren<Terrain>(true))
        {
            TerrainData td = ter.terrainData;
            foreach (TerrainLayer l in td.terrainLayers) if (l && l.diffuseTexture) texs.Add(l.diffuseTexture);
            terrenos++;
        }
        int usadas = texs.Count, novasM = 0, novosMa = 0, novasT = 0;
        foreach (Texture2D t in texs)
        {
            if (AssetDatabase.Contains(t)) continue;
            Comprime(t);
            AssetDatabase.AddObjectToAsset(t, Conteiner(OrigemDe(t), PastaRecursos)); novasT++;
        }
        foreach (Mesh m in malhas)
        {
            if (AssetDatabase.Contains(m)) continue;
            m.UploadMeshData(false);
            AssetDatabase.AddObjectToAsset(m, Conteiner(OrigemDe(m), PastaRecursos)); novasM++;
        }
        foreach (Material m in mats)
        {
            if (AssetDatabase.Contains(m)) continue;
            AssetDatabase.AddObjectToAsset(m, Conteiner(OrigemDe(m), PastaRecursos)); novosMa++;
        }
        // A02/A03: tudo o que o conversor criou com origem conhecida (malhas de colisor e de pele, clipes,
        // texturas secundárias, fontes, skins, tabelas) vai para o contêiner do arquivo de origem.
        foreach (var kv in S5.Mundo.Origem.ToList())
        {
            UnityEngine.Object o = kv.Key;
            if (o == null || jaSalvos.Contains(o)) continue;
            if (!AssetDatabase.Contains(o))
            {
                if (o is Texture2D t) { Comprime(t); novasT++; }
                else if (o is Mesh m) { m.UploadMeshData(false); novasM++; }
                else if (o is Material) novosMa++;
                AssetDatabase.AddObjectToAsset(o, Conteiner(kv.Value, PastaRecursos));
            }
            jaSalvos.Add(o);
        }
        int i = 0;
        var alfasDoTerreno = new List<(TerrainData td, Color32[][] px)>();
        foreach (Terrain ter in raiz.GetComponentsInChildren<Terrain>(true))
        {
            TerrainData td = ter.terrainData;
            alfasDoTerreno.Add((td, td.alphamapTextures.Select(x => x.GetPixels32()).ToArray()));
            foreach (TerrainLayer l in td.terrainLayers) if (l && !AssetDatabase.Contains(l)) { l.name = $"{tile}_camada{i++}"; AssetDatabase.AddObjectToAsset(l, doTile); }
            td.name = $"{tile}_terreno";
            if (!AssetDatabase.Contains(td)) AssetDatabase.AddObjectToAsset(td, doTile);
            if (ter.materialTemplate && !AssetDatabase.Contains(ter.materialTemplate)) { ter.materialTemplate.name = $"{tile}_terreno_mat"; AssetDatabase.AddObjectToAsset(ter.materialTemplate, doTile); }
        }
        // Unity 6.3: a primeira gravação de um TerrainData novo grava os mapas de alfa no padrão (só a camada 0),
        // e o chão saía só com a 1ª camada (38 de 38 tiles, 2026-11-18). Reescrever os pixels e gravar de novo
        // preserva os alfas (reproduzido num projeto à parte, spikes K/L em tests/bench/2026-11-18-terreno).
        if (alfasDoTerreno.Count > 0)
        {
            AssetDatabase.SaveAssets();
            foreach (var (td, px) in alfasDoTerreno)
                for (int k = 0; k < px.Length && k < td.alphamapTextures.Length; k++)
                { var x = td.alphamapTextures[k]; x.SetPixels32(px[k]); x.Apply(); EditorUtility.SetDirty(x); }
            AssetDatabase.SaveAssets();
        }
        GuardaExternos(mundo, raiz, tile);
        PrefabUtility.SaveAsPrefabAsset(raiz, $"{Pasta}/{tile}.prefab");
        int objs = raiz.GetComponentsInChildren<Transform>(true).Length;
        return (objs, novasM, novosMa, novasT, terrenos, usadas);
    }

    const string PastaExternos = "Assets/Convertido/Externos";

    // U04: os scripts do tile referenciam hierarquias de outros arquivos (efeitos PS[n], modelos). No 2.5 elas
    // eram objetos de outro bundle; aqui cada uma vira um prefab ligado à instância, e a referência do script
    // passa a apontar para o objeto correspondente no prefab. O jogo usa Instantiate, que aceita prefab.
    static readonly HashSet<string> referenciasExternas = new HashSet<string>();
    internal static int ExternosGravados, ReferenciasTrocadas, ReferenciasSemPrefab;
    static void GuardaExternos(S5.Mundo mundo, GameObject raiz, string tile)
    {
        GameObject guarda = mundo.Guarda;
        if (guarda == null || guarda.transform.childCount == 0) return;
        string pasta = $"{PastaExternos}/{tile}";
        Directory.CreateDirectory(Path.Combine(Application.dataPath, "..", pasta));
        int i = 0;
        foreach (Transform f in guarda.transform.Cast<Transform>().ToList())
        {
            string limpo = new string(f.name.Select(c => char.IsLetterOrDigit(c) || "_-".IndexOf(c) >= 0 ? c : '_').ToArray());
            PrefabUtility.SaveAsPrefabAssetAndConnect(f.gameObject, $"{pasta}/{limpo}_{i++}.prefab", InteractionMode.AutomatedAction);
            ExternosGravados++;
        }
        foreach (MonoBehaviour mb in raiz.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (mb == null) continue;
            var so = new SerializedObject(mb);
            var it = so.GetIterator();
            bool mudou = false;
            while (it.Next(true))
            {
                if (it.propertyType != SerializedPropertyType.ObjectReference || it.name == "m_Script") continue;
                UnityEngine.Object alvo = it.objectReferenceValue;
                if (alvo == null) continue;
                GameObject go = alvo as GameObject ?? (alvo as Component)?.gameObject;
                if (go == null || go.transform.root == raiz.transform) continue;
                UnityEngine.Object noPrefab = PrefabUtility.GetCorrespondingObjectFromSource(alvo);
                if (noPrefab != null) { it.objectReferenceValue = noPrefab; mudou = true; ReferenciasTrocadas++; }
                else ReferenciasSemPrefab++;
            }
            if (mudou) so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    static string OrigemDe(UnityEngine.Object o) => S5.Mundo.Origem.TryGetValue(o, out string n) ? n : "sem-origem";

    // E5: a textura já tem os bytes e o formato originais; recomprimir perderia conteúdo.
    static void Comprime(Texture2D t)
    {
        return;
        if (t.format == TextureFormat.DXT1 || t.format == TextureFormat.DXT5) return;
        if (t.width % 4 != 0 || t.height % 4 != 0) return;
        bool alfa = t.GetPixels32().Any(c => c.a < 250);
        EditorUtility.CompressTexture(t, alfa ? TextureFormat.DXT5 : TextureFormat.DXT1, TextureCompressionQuality.Normal);
    }

    // Fase 1, passo 4: cena inicial do jogo (mainData) com scripts, referências e prefabs do sharedassets0.
    public static void ConverteInicio()
    {
        int codigo = 0;
        try { MontaInicio(); }
        catch (Exception e) { Debug.LogError("[F1] falhou: " + e); codigo = 1; }
        EditorApplication.Exit(codigo);
    }

    // Cena inicial: objetos do mainData, referências e prefabs do sharedassets0, e a pasta Resources
    // com as entradas do ResourceManager original que não são shader (guixdtdatas, GameTips).
    internal static string RelatorioInicio;

    public static void MontaInicio()
    {
        conteineres.Clear();
        var cena = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
        S5.Mundo.LimpaCaches();
        var loja = new S5.Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
        ConfiguraTagsECamadas(loja);
        var mundo = new S5.Mundo(loja) { LigarScripts = true };
        GameObject raiz = mundo.InstanciaCena("maindata");
        mundo.ResolvePendentes();
        // a raiz "maindata" sai da frente: os objetos da cena original ficam na raiz da cena
        foreach (Transform t in raiz.transform.Cast<Transform>().ToList()) t.SetParent(null, true);
        UnityEngine.Object.DestroyImmediate(raiz);
        int recursos = PastaResources(loja, mundo);
        int salvos = 0;
        Directory.CreateDirectory(Path.Combine(Application.dataPath, "Convertido/Recursos"));
        foreach (var kv in S5.Mundo.Origem.ToList())
        {
            if (kv.Key == null || AssetDatabase.Contains(kv.Key)) continue;
            if (kv.Key is Texture2D t) Comprime(t);
            if (kv.Key is Mesh m) m.UploadMeshData(false);
            AssetDatabase.AddObjectToAsset(kv.Key, Conteiner(kv.Value, PastaRecursos)); salvos++;
        }
        AssetDatabase.SaveAssets();
        // MY STUFF (item 3 da docs/FILA.md, 2ª tentativa, 2026-11-19): os três painéis do UserEquip desenham com
        // GUI.depth 9. No Unity 6 o primeiro componente ligado fica por cima, e o fundo do Panel_UserClothes cobria
        // os outros dois (tests/bench/2026-11-19-camada-azul). A 1ª tentativa (executionOrder) não muda a ordem do
        // OnGUI. Aqui o Panel_UserClothes vai para depois dos outros painéis; o código original não muda.
        // Desvio registrado: a ordem dos componentes do UserEquip difere do main.unity3d.
        foreach (var go in UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var roupas = go.GetComponents<Component>().FirstOrDefault(c => c != null && c.GetType().Name == "Panel_UserClothes");
            if (roupas == null) continue;
            int passos = 0;
            while (go.GetComponents<Component>().Last() != roupas && UnityEditorInternal.ComponentUtility.MoveComponentDown(roupas)) passos++;
            Debug.Log($"[MontaInicio] {go.name}: Panel_UserClothes movido {passos} posição(ões) para o fim");
        }
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(cena, $"{Pasta}/Inicio.unity");
        var rel = new StringBuilder();
        rel.AppendLine(mundo.Relatorio.ToString());
        rel.AppendLine($"referências: ligadas {mundo.RefsLigadas}, nulas no original {mundo.RefsNulas}, sem alvo {mundo.RefsSemAlvo}");
        foreach (var kv in mundo.SemAlvoPorTipo.OrderByDescending(k => k.Value)) rel.AppendLine($"  sem alvo — {kv.Key}: {kv.Value}");
        rel.AppendLine($"hierarquias criadas como prefab: {mundo.PrefabsCriados}; assets gravados: {salvos}; Resources: {recursos}");
        foreach (var kv in mundo.Contadores.Where(k => k.Key.StartsWith("campo sem conversão") || k.Key.StartsWith("áudio") || k.Key.StartsWith("ScriptableObject"))) rel.AppendLine($"  {kv.Key}: {kv.Value}");
        // O comando único troca a pasta do relatório (B36: nenhuma rodada sobrescreve bancada antiga).
        string pastaRel = RelatorioInicio ?? Path.Combine(Raiz, "tests/bench/2026-11-16-f1-4a-login");
        Directory.CreateDirectory(pastaRel);
        File.WriteAllText(Path.Combine(pastaRel, "inicio-relatorio.txt"), rel.ToString());
        Debug.Log("[F1] início:\n" + rel);
    }

    // Entradas do ResourceManager do mainData (Resources.Load do código original), menos shaders e
    // texturas de terreno, que entram no passo 5.
    static int PastaResources(S5.Loja loja, S5.Mundo mundo)
    {
        var sf = loja.Arquivo("maindata");
        var rm = sf.Objects.First(x => x.ClassId == 147);
        var d = loja.Le(sf, rm);
        string pasta = "Assets/Resources";
        Directory.CreateDirectory(Path.Combine(Application.dataPath, "Resources"));
        int n = 0;
        foreach (object item in (object[])d["m_Container"])
        {
            var par = (Dictionary<string, object>)item;
            string nome = (string)par["first"];
            if (nome.StartsWith("shaders/") || nome.StartsWith("splats/") || nome.StartsWith("water/") || nome.StartsWith("details/")) continue;
            var (tsf, to) = loja.Resolve(sf, par["second"]);
            if (to == null) { Debug.LogWarning("[F1] Resources sem alvo: " + nome); continue; }
            if (to.ClassId == 114 && mundo.ObjetoDoConteiner(sf, par["second"], typeof(ScriptableObject)) is ScriptableObject so)
            { AssetDatabase.DeleteAsset($"{pasta}/{nome}.asset"); AssetDatabase.CreateAsset(so, $"{pasta}/{nome}.asset"); n++; }
            else if (to.ClassId == 49 && mundo.ObjetoDoConteiner(sf, par["second"], typeof(TextAsset)) is TextAsset ta)
            { File.WriteAllText(Path.Combine(Application.dataPath, "Resources", (string.IsNullOrEmpty(ta.name) ? nome : ta.name) + ".txt"), ta.text); n++; }
            else Debug.LogWarning($"[F1] Resources sem conversão: {nome} (classe {to.ClassId})");
        }
        AssetDatabase.Refresh();
        return n;
    }

    // Tags e camadas do projeto original (TagManager do mainData) gravadas nas configurações do projeto.
    static void ConfiguraTagsECamadas(S5.Loja loja)
    {
        var sf = loja.Arquivo("maindata");
        var o = sf.Objects.First(x => x.ClassId == 78);
        var d = loja.Le(sf, o);
        var tags = ((object[])d["tags"]).Select(t => t as string).Where(t => !string.IsNullOrEmpty(t)).ToArray();
        S5.Mundo.TagsDoProjeto = ((object[])d["tags"]).Select(t => t as string).ToArray();
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var pt = tm.FindProperty("tags");
        pt.ClearArray();
        for (int i = 0; i < tags.Length; i++) { pt.InsertArrayElementAtIndex(i); pt.GetArrayElementAtIndex(i).stringValue = tags[i]; }
        var pl = tm.FindProperty("layers");
        for (int i = 8; i < 32; i++)
            if (d.TryGetValue("User Layer " + i, out object n) && n is string s && s.Length > 0) pl.GetArrayElementAtIndex(i).stringValue = s;
        tm.ApplyModifiedProperties();
        Debug.Log($"[F1] tags: {tags.Length}; camadas definidas: {string.Join(", ", Enumerable.Range(8, 24).Select(i => LayerMask.LayerToName(i)).Where(x => x.Length > 0))}");
    }

    // Build Web da cena inicial original (Inicio.unity), com o manifesto dos bundles para não remover classes.
    public static void CompilaInicio()
    {
        int codigo = 0;
        try
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;
            string saida = Path.Combine(Raiz, "derived/webgl-inicio");
            string manifesto = Path.Combine(Raiz, "derived/bundles-webgl/bundles-webgl.manifest");
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { $"{Pasta}/Inicio.unity" }, locationPathName = saida, target = BuildTarget.WebGL, assetBundleManifestPath = manifesto });
            Debug.Log($"[F1] build início: {r.summary.result}; {r.summary.totalSize / 1048576} MB; erros {r.summary.totalErrors}");
            if (r.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) codigo = 1;
        }
        catch (Exception e) { Debug.LogError("[F1] falhou: " + e); codigo = 1; }
        EditorApplication.Exit(codigo);
    }

    // Build Web do teste de voo: câmera com F1Voo (que cria o CarregadorDeTiles), luz e neblina.
    public static void CompilaVoo()
    {
        int codigo = 0;
        try
        {
            var cena = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
            var zona = AssetDatabase.LoadAssetAtPath<S6CorDaZona>($"{Pasta}/CorDaZona.asset");
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = zona ? zona.neblina : Color.gray; RenderSettings.fogDensity = zona ? zona.densidade : 0.005f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.45f, 0.45f, 0.45f);
            var sol = new GameObject("sol").AddComponent<Light>(); sol.type = LightType.Directional; sol.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var cam = new GameObject("camera").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = RenderSettings.fogColor; cam.nearClipPlane = 0.5f;
            cam.gameObject.AddComponent<F1Voo>();
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(cena, "Assets/S6/F1Voo.unity");
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;
            string saida = Path.Combine(Raiz, "derived/webgl-f1voo");
            // O manifesto dos bundles diz ao build quais classes do motor os bundles usam;
            // sem ele, o build remove classes como TerrainLayer, que só aparecem nos bundles.
            string manifesto = Path.Combine(Raiz, "derived/bundles-webgl/bundles-webgl.manifest");
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/S6/F1Voo.unity" }, locationPathName = saida, target = BuildTarget.WebGL, assetBundleManifestPath = manifesto });
            Debug.Log($"[F1] build voo: {r.summary.result}; {r.summary.totalSize / 1048576} MB; erros {r.summary.totalErrors}");
            if (r.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) codigo = 1;
        }
        catch (Exception e) { Debug.LogError("[F1] falhou: " + e); codigo = 1; }
        EditorApplication.Exit(codigo);
    }

    // Nomeia os bundles (um por tile, um por arquivo de origem) e gera para WebGL.
    public static void GeraBundles()
    {
        int codigo = 0;
        try
        {
            foreach (string guid in AssetDatabase.FindAssets("", new[] { Pasta }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetDatabase.IsValidFolder(p)) continue;
                var imp = AssetImporter.GetAtPath(p);
                string nome = Path.GetFileNameWithoutExtension(p).ToLowerInvariant();
                if (p.StartsWith(PastaRecursos + "/")) imp.assetBundleName = "rec/" + nome;
                else if (nome.StartsWith("map_")) imp.assetBundleName = "tile/" + nome;   // prefab e contêiner do tile
                else imp.assetBundleName = "";
            }
            AssetDatabase.SaveAssets();
            string saida = Path.Combine(Raiz, "derived/bundles-webgl");
            Directory.CreateDirectory(saida);
            var m = BuildPipeline.BuildAssetBundles(saida, BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.WebGL);
            File.Copy(Path.Combine(Application.dataPath, "Convertido/indice-tiles.json"), Path.Combine(saida, "indice-tiles.json"), true);
            long total = Directory.GetFiles(saida, "*", SearchOption.AllDirectories).Sum(f => new FileInfo(f).Length);
            Debug.Log($"[F1] bundles: {m.GetAllAssetBundles().Length}; total {total / 1048576} MB");
        }
        catch (Exception e) { Debug.LogError("[F1] falhou: " + e); codigo = 1; }
        EditorApplication.Exit(codigo);
    }
}
