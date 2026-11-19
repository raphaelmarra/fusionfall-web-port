// Motor de conversão por caminho original (Fase 1, passo 4a; decisões D1, D2 e D4 de docs/MAPA-DO-CLIENTE.md).
// Para cada bundle original, cada caminho do m_Container vira um arquivo do projeto, e o caminho original
// vira o nome de carga no AssetBundle convertido. O código original pede os assets por esse caminho.
//   Unity -batchmode -projectPath client -executeMethod ConversorDeBundles.Tudo -quit
// Variável FF_BUNDLES (opcional): lista de bundles originais separada por vírgula.
// Padrão: os 6 bundles dos grupos CharacterCreation e CharacterSelection do manifesto (tela de login).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using OpenFusion.Unity25;
using UnityEditor;
using UnityEngine;
using Dict = System.Collections.Generic.Dictionary<string, object>;

public static class ConversorDeBundles
{
    const string Pasta = "Assets/Convertido/PorCaminho";
    // Grupos CharacterCreation, CharacterSelection e Tutorial do manifesto (FF_BUNDLES troca a lista).
    static readonly string[] Padrao = { "LobbyMusic.resourceFile", "CharacterCreation.resourceFile", "TableData.resourceFile", "CharTexture.resourceFile", "CharacterSelection.resourceFile", "Icons.resourceFile", "Effects.resourceFile", "Tutorial.resourceFile", "NpcTexture.resourceFile" };
    // Tiles do grupo Tutorial, como bundles de cena (decisão D3). FF_TILES troca a lista.
    static readonly string[] TilesPadrao = { "Map_00_00", "Map_01_00", "Map_02_00", "Map_00_01", "Map_01_01", "Map_02_01", "Map_00_02", "Map_01_02", "Map_02_02" };
    // Classes que não viram asset neste passo: MonoScript (código já compilado), Shader (passo 5),
    // TerrainData (o terreno vem dentro do prefab do tile; o código não o carrega por caminho).
    static readonly Dictionary<int, string> ForaDoPasso = new Dictionary<int, string> { [115] = "script (código já compilado)", [48] = "shader (passo 5)", [156] = "TerrainData (vem no prefab do tile)", [1029] = "NamedObject .nif do Nano (o código pede o .kfm, classe 1)" };
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
    // O comando único (Migracao.Rodada) troca a saída do build e a pasta do relatório.
    internal static string Saida = Path.Combine(Raiz, "derived/webgl-login");
    internal static string Relatorio = Path.Combine(Raiz, "tests/bench/2026-11-16-f1-4a-tutorial");
    internal static readonly StringBuilder rel = new StringBuilder();
    static void R(string s) { rel.AppendLine(s); Debug.Log("[4a] " + s); }

    // Ajustes de importação das texturas gravadas em PNG (lidos pelo AssetPostprocessor abaixo).
    internal static readonly Dictionary<string, Texture25> ajustes = new Dictionary<string, Texture25>();

    // Dono de cada objeto original: o bundle que contém o arquivo serializado dele (indice-bundles.tsv).
    // O asset que os outros objetos referenciam fica no bundle dono (ou no rec/ do arquivo do dono);
    // os outros bundles que listam o mesmo caminho recebem cópia. Assim um bundle convertido só depende
    // dos bundles de que o original dependia (rodada completa 130544: a regra "primeiro bundle fica com o
    // asset" criou 1.368 dependências entre resourceFiles e o OOM no login).
    static Dictionary<string, string> donoDe = new Dictionary<string, string>();
    static S5.Loja lojaAtual;
    static bool EhDono(Entrada e) => e.Sf != null && lojaAtual != null && donoDe.TryGetValue(lojaAtual.NomeDe(e.Sf), out string d) && string.Equals(d, e.Bundle, StringComparison.OrdinalIgnoreCase);
    // Dependências permitidas de cada bundle (minúsculas): fecho dos arquivos externos do original.
    internal static Dictionary<string, HashSet<string>> Permitidas = new Dictionary<string, HashSet<string>>();
    internal static int DependenciasForaDoOriginal;

    internal sealed class Entrada
    {
        public string Bundle, Caminho, Arquivo;
        public SerializedFile Sf; public ObjectInfo O;   // objeto original do caminho
        public object PPtr; public SerializedFile Dono;  // PPtr do m_Container e o arquivo que o contém
        public string Falha;
    }

    // Reconverte só a cena inicial e recompila, com os bundles já gerados.
    public static void InicioECompila()
    {
        int codigo = 0;
        try { ConverteMundo.MontaInicio(); ConfereValores(); Compila(); }
        catch (Exception e) { R("FALHOU: " + e); codigo = 1; }
        File.AppendAllText(Path.Combine(Relatorio, "conversao.txt"), rel.ToString());
        EditorApplication.Exit(codigo);
    }

    // Só confere os valores e recompila a cena com os bundles já gerados.
    public static void SoCompila()
    {
        int codigo = 0;
        try { ConfereValores(); Compila(); }
        catch (Exception e) { R("FALHOU: " + e); codigo = 1; }
        File.AppendAllText(Path.Combine(Relatorio, "conversao.txt"), rel.ToString());
        EditorApplication.Exit(codigo);
    }

    public static void Tudo()
    {
        int codigo = 0;
        try
        {
            var entradas = Converte();
            ConverteMundo.MontaInicio();
            GeraBundles(entradas);
            ConfereValores();
            Compila();
        }
        catch (Exception e) { R("FALHOU: " + e); codigo = 1; }
        Directory.CreateDirectory(Relatorio);
        File.WriteAllText(Path.Combine(Relatorio, "conversao.txt"), rel.ToString());
        EditorApplication.Exit(codigo);
    }

    internal static List<Entrada> Converte()
    {
        string env = Environment.GetEnvironmentVariable("FF_BUNDLES");
        string[] bundles = string.IsNullOrEmpty(env) ? Padrao : env.Split(',').Select(b => b.Trim()).ToArray();
        string tsv = Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv");
        AssetDatabase.DeleteAsset(Pasta);
        S5.Mundo.LimpaCaches();
        var loja = CalculaPermitidas(bundles);
        var mundo = new S5.Mundo(loja) { LigarScripts = true };
        return ConverteCom(bundles, tsv, loja, mundo);
    }

    // Portão do original: para cada bundle, os bundles de que o arquivo original dependia (fecho). Lê só o índice e os
    // arquivos originais; não converte nada. Usado pela conversão e pela fase incremental.
    internal static S5.Loja CalculaPermitidas(string[] bundles)
    {
        string tsv = Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv");
        var internos = File.ReadAllLines(tsv).Select(l => l.Split('\t')).Where(p => p.Length == 2)
            .GroupBy(p => p[1]).ToDictionary(g => g.Key, g => g.Select(p => p[0]).ToList());
        var loja = new S5.Loja(tsv);
        lojaAtual = loja;
        donoDe = File.ReadAllLines(tsv).Select(l => l.Split('\t')).Where(p => p.Length == 2)
            .GroupBy(p => p[0].ToLowerInvariant()).ToDictionary(g => g.Key, g => g.First()[1]);
        Permitidas = new Dictionary<string, HashSet<string>>();
        HashSet<string> Externos(string bundle)
        {
            var r = new HashSet<string>();
            foreach (string interno in internos.TryGetValue(bundle, out var li) ? li : new List<string>())
            {
                SerializedFile xsf = loja.Arquivo(interno);
                if (xsf == null) continue;
                foreach (string ex in xsf.Externals)
                    if (donoDe.TryGetValue(Path.GetFileName(ex).ToLowerInvariant(), out string d) && d != bundle) r.Add(d);
            }
            return r;
        }
        foreach (string b in bundles)
        {
            var fecho = new HashSet<string>(); var pilha = new Stack<string>(Externos(b));
            while (pilha.Count > 0) { string x = pilha.Pop(); if (fecho.Add(x)) foreach (string y in Externos(x)) pilha.Push(y); }
            Permitidas[b.ToLowerInvariant()] = new HashSet<string>(fecho.Select(x => x.ToLowerInvariant()));
        }
        return loja;
    }

    static List<Entrada> ConverteCom(string[] bundles, string tsv, S5.Loja loja, S5.Mundo mundo)
    {
        var internos = File.ReadAllLines(tsv).Select(l => l.Split('\t')).Where(p => p.Length == 2)
            .GroupBy(p => p[1]).ToDictionary(g => g.Key, g => g.Select(p => p[0]).ToList());

        // 1. Índice: caminho original → objeto original
        var entradas = new List<Entrada>();
        foreach (string b in bundles)
            foreach (string interno in internos.TryGetValue(b, out var l) ? l : new List<string>())
            {
                SerializedFile sf = loja.Arquivo(interno);
                if (sf == null) continue;
                foreach (ObjectInfo ab in loja.Objetos(sf).Where(o => o.ClassId == 142))
                    foreach (object item in (object[])loja.Le(sf, ab)["m_Container"])
                    {
                        var par = (Dict)item;
                        object pptr = ((Dict)par["second"])["asset"];
                        var (tsf, to) = loja.Resolve(sf, pptr);
                        entradas.Add(new Entrada { Bundle = b, Caminho = (string)par["first"], Sf = tsf, O = to, PPtr = pptr, Dono = sf, Falha = to == null ? "não resolvido" : null });
                    }
            }
        R($"caminhos: {entradas.Count} em {bundles.Length} bundles");
        foreach (var g in entradas.GroupBy(e => e.Bundle)) R($"  {g.Key}: {g.Count()} ({string.Join(", ", g.Where(e => e.O != null).GroupBy(e => e.O.ClassId).Select(c => $"classe {c.Key}: {c.Count()}"))})");

        string ArquivoDe(Entrada e, string ext)
        {
            string limpo = new string(e.Caminho.Select(c => char.IsLetterOrDigit(c) || " _-./".IndexOf(c) >= 0 ? c : '_').ToArray());
            return $"{Pasta}/{e.Bundle}/{limpo}{ext}";
        }
        string Disco(string projeto) => Path.Combine(Raiz, "client", projeto);

        // 2. Texturas em PNG, importadas de uma vez; o cache do conversor passa a usar o asset importado
        var texs = entradas.Where(e => e.Falha == null && e.O.ClassId == 28).ToList();
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var e in texs)
            {
                try
                {
                    // E5: asset com os bytes, o formato e os mipmaps originais (antes: PNG recomprimido pelo importador)
                    Texture25 t25 = Texture25.From(loja.Le(e.Sf, e.O));
                    var t = S5.Mundo.TexturaOriginal(t25);
                    e.Arquivo = ArquivoDaTextura(e.Bundle, e.Caminho, t25.Name);
                    Directory.CreateDirectory(Path.GetDirectoryName(Disco(e.Arquivo)));
                    AssetDatabase.CreateAsset(t, e.Arquivo);
                }
                catch (Exception x) { e.Falha = "textura: " + x.GetType().Name; }
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.Refresh();
        foreach (var e in texs.Where(e => e.Falha == null))
        {
            var t = AssetDatabase.LoadAssetAtPath<Texture2D>(e.Arquivo);
            if (t == null) e.Falha = "textura não importou"; else if (EhDono(e)) S5.Mundo.UsaTextura(e.Sf, e.O.PathId, t);
        }
        R($"texturas: {texs.Count(e => e.Falha == null)} de {texs.Count}");

        // 3. Áudio Ogg Vorbis em .ogg, importado de uma vez
        var sons = entradas.Where(e => e.Falha == null && e.O.ClassId == 83).ToList();
        AssetDatabase.StartAssetEditing();
        try { foreach (var e in sons) { e.Arquivo = mundo.GravaOgg(e.Sf, e.O, ArquivoDe(e, ".ogg")); if (e.Arquivo == null) e.Falha = "áudio fora do formato Ogg"; } }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.Refresh();
        foreach (var e in sons.Where(e => e.Falha == null))
        {
            var c = AssetDatabase.LoadAssetAtPath<AudioClip>(e.Arquivo);
            if (c == null) e.Falha = "áudio não importou"; else if (EhDono(e)) S5.Mundo.UsaAudio(e.Sf, e.O.PathId, c);
        }
        R($"áudios: {sons.Count(e => e.Falha == null)} de {sons.Count}");

        // 3b. Materiais por caminho: o material vira um .mat próprio (as texturas dele, se não forem
        // caminhos, vão para o contêiner rec do arquivo de origem no passo 5)
        var materiaisPorCaminho = new List<(Entrada e, Material m)>();
        foreach (var e in entradas.Where(e => e.Falha == null && e.O.ClassId == 21))
        {
            var m = mundo.ObjetoDoConteiner(e.Dono, e.PPtr, typeof(Material)) as Material;
            if (m == null) e.Falha = "material não convertido"; else materiaisPorCaminho.Add((e, m));
        }
        foreach (var e in entradas.Where(e => e.Falha == null && ForaDoPasso.ContainsKey(e.O.ClassId)))
            e.Falha = "fora do passo: " + ForaDoPasso[e.O.ClassId];

        // 4. Tabelas (ScriptableObject) e modelos (hierarquias)
        var tabelas = new List<(Entrada e, ScriptableObject so)>();
        var raizes = new Dictionary<GameObject, Entrada>();
        var repetidos = new List<(Entrada e, Entrada primeira)>();
        var copias = new List<(Entrada e, Entrada primeira)>();
        foreach (var e in entradas.Where(e => e.Falha == null && (e.O.ClassId == 114 || e.O.ClassId == 1 || e.O.ClassId == 4)))
        {
            try
            {
                if (e.O.ClassId == 114)
                {
                    var o = mundo.ObjetoDoConteiner(e.Dono, e.PPtr, typeof(ScriptableObject)) as ScriptableObject;
                    if (o == null) e.Falha = "tabela não convertida"; else tabelas.Add((e, o));
                    continue;
                }
                var go = mundo.ObjetoDoConteiner(e.Dono, e.PPtr, typeof(GameObject)) as GameObject;
                if (go == null) { e.Falha = "modelo não convertido"; continue; }
                while (go.transform.parent != null && go.transform.parent.name != "Prefabs (originais desativados)") go = go.transform.parent.gameObject;
                if (raizes.ContainsKey(go))
                {
                    // o m_Container original repete o mesmo caminho para a mesma raiz: a entrada usa o mesmo prefab
                    // mesmo bundle e mesmo caminho: reaproveita o prefab. Outro bundle ou outro caminho:
                    // cópia própria, porque no Unity 6 um asset só pode estar em um bundle e o
                    // ResourceLocator original procura o caminho no índice de cada bundle.
                    if (raizes[go].Caminho == e.Caminho && raizes[go].Bundle == e.Bundle) repetidos.Add((e, raizes[go]));
                    else if (!EhDono(raizes[go]) && EhDono(e)) { copias.Add((raizes[go], e)); raizes[go] = e; }   // o prefab principal fica no dono
                    else copias.Add((e, raizes[go]));
                    continue;
                }
                raizes[go] = e;
            }
            catch (Exception x) { e.Falha = "objeto: " + x.GetType().Name + " " + x.Message; }
        }
        mundo.ResolvePendentes();
        foreach (var e in entradas.Where(e => e.Falha == null && e.O.ClassId != 28 && e.O.ClassId != 83 && e.O.ClassId != 114 && e.O.ClassId != 1 && e.O.ClassId != 4 && e.O.ClassId != 21))
            e.Falha = "classe sem conversão por caminho: " + e.O.ClassId;

        // 5. Tabelas como assets próprios; recursos internos em rec/<arquivo de origem>
        foreach (var (e, so) in tabelas)
        {
            e.Arquivo = ArquivoDe(e, ".asset");
            Directory.CreateDirectory(Path.GetDirectoryName(Disco(e.Arquivo)));
            if (AssetDatabase.Contains(so)) AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(so), e.Arquivo);
            else AssetDatabase.CreateAsset(so, e.Arquivo);
        }
        // os materiais por caminho são gravados depois das texturas internas (abaixo): gravados antes, a referência
        // à textura ainda sem asset podia sair nula no disco (rodada 4: minimap.mat sem _MainTex)
        // material sem entrada no bundle dono vai para o rec/ do dono (fica fora deste conjunto)
        var matsPorCaminho = new HashSet<UnityEngine.Object>(materiaisPorCaminho.Where(x => EhDono(x.e)).Select(x => (UnityEngine.Object)x.m));
        int recursos = 0;
        var conteineres = new Dictionary<string, string>();
        var partesRec = new Dictionary<string, (int parte, int n)>();
        foreach (var kv in S5.Mundo.Origem.ToList())
        {
            if (kv.Key == null || AssetDatabase.Contains(kv.Key) || matsPorCaminho.Contains(kv.Key)) continue;
            if (kv.Key is Mesh m) m.UploadMeshData(false);
            // partes de 64 objetos (ver ConverteMundo.Conteiner): a pré-carga é por arquivo
            partesRec.TryGetValue(kv.Value, out var pr);
            if (pr.n >= ConverteMundo.ObjetosPorParte) { pr.parte++; pr.n = 0; }
            pr.n++; partesRec[kv.Value] = pr;
            string chaveParte = $"{kv.Value}__p{pr.parte}";
            if (!conteineres.TryGetValue(chaveParte, out string cont))
            {
                cont = $"{Pasta}/rec/{chaveParte}.asset";
                Directory.CreateDirectory(Path.GetDirectoryName(Disco(cont)));
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<ConteinerDeTile>(), cont);
                conteineres[chaveParte] = cont;
            }
            AssetDatabase.AddObjectToAsset(kv.Key, cont); recursos++;
        }
        AssetDatabase.SaveAssets();
        foreach (var (e, m) in materiaisPorCaminho)
        {
            e.Arquivo = ArquivoDe(e, ".mat");
            Directory.CreateDirectory(Path.GetDirectoryName(Disco(e.Arquivo)));
            // o material principal fica na entrada do bundle dono; outro bundle ou outro caminho ganha cópia própria
            AssetDatabase.CreateAsset(EhDono(e) && !AssetDatabase.Contains(m) ? m : new Material(m) { name = m.name }, e.Arquivo);
        }
        AssetDatabase.SaveAssets();
        R($"tabelas: {tabelas.Count}; recursos internos gravados: {recursos} em {conteineres.Count} contêineres");

        // 6. Modelos como prefabs. Unity 2.5 grava todo GameObject de bundle de recursos inativo
        // (88.765 de 88.765 medidos) e o Instantiate ativa a cópia; aqui o prefab é gravado ativo.
        foreach (var kv in raizes)
        {
            var e = kv.Value; GameObject go = kv.Key;
            go.transform.SetParent(null, false);
            foreach (Transform t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.SetActive(true);
            e.Arquivo = ArquivoDe(e, ".prefab");
            Directory.CreateDirectory(Path.GetDirectoryName(Disco(e.Arquivo)));
            PrefabUtility.SaveAsPrefabAsset(go, e.Arquivo, out bool ok);
            if (!ok) e.Falha = "prefab não gravou";
            UnityEngine.Object.DestroyImmediate(go);
        }
        // A troca do prefab principal para o bundle dono transforma a entrada antiga em cópia; cópias registradas antes
        // apontam para ela. Segue a cadeia até a entrada que gravou o prefab (rodada completa 202341: 8.629 caminhos
        // ficavam «cópia sem original» quando a cópia vinha antes da entrada antiga na lista).
        var copiaDe = new Dictionary<Entrada, Entrada>();
        foreach (var (e, primeira) in copias) copiaDe[e] = primeira;
        Entrada Principal(Entrada p) { for (int passo = 0; passo < 64 && copiaDe.TryGetValue(p, out Entrada q); passo++) p = q; return p; }
        foreach (var (e, primeiraRegistrada) in copias)
        {
            Entrada primeira = Principal(primeiraRegistrada);
            if (primeira.Arquivo == null || primeira.Falha != null) { e.Falha = "cópia sem original: " + primeira.Caminho; continue; }
            e.Arquivo = ArquivoDe(e, ".prefab");
            Directory.CreateDirectory(Path.GetDirectoryName(Disco(e.Arquivo)));
            if (!AssetDatabase.CopyAsset(primeira.Arquivo, e.Arquivo)) e.Falha = "cópia do prefab falhou";
        }
        // depois das cópias: a primeira entrada de um caminho repetido pode ter virado cópia
        foreach (var (e, primeira) in repetidos) e.Arquivo = primeira.Arquivo;
        R($"modelos: {raizes.Count(kv => kv.Value.Falha == null)} de {raizes.Count}; caminhos repetidos no m_Container original: {repetidos.Count}; cópias para outro bundle ou caminho: {copias.Count}");
        AssetDatabase.SaveAssets();
        AuditoriaHash.GravaMapa(loja, "bundles");

        // Relatório: critério 1 do cenário
        int fora = entradas.Count(e => e.Falha != null && e.Falha.StartsWith("fora do passo"));
        int sem = entradas.Count(e => e.Falha != null || e.Arquivo == null) - fora;
        R($"CRITÉRIO 1: {entradas.Count} caminhos, {entradas.Count - sem - fora} com asset, {sem} sem asset, {fora} fora do passo (classes 115, 48 e 156)");
        foreach (var g in entradas.Where(e => e.Falha != null || e.Arquivo == null).GroupBy(e => e.Falha ?? "sem arquivo"))
            R($"  sem asset — {g.Key}: {g.Count()} (ex.: {g.First().Bundle} {g.First().Caminho})");
        R("contadores do conversor:");
        foreach (var kv in mundo.Contadores.OrderBy(k => k.Key)) R($"  {kv.Key}: {kv.Value}");
        return entradas;
    }

    // Lê de volta, do disco, os valores (não só as chaves) do manifesto e das tabelas de texto.
    internal static void ConfereValores()
    {
        string arq = File.ReadAllText(Path.Combine(Raiz, "client/Assets/Convertido/Recursos/sharedassets0.assets.asset"));
        // só o bloco do objeto do manifesto: de m_CharacterCreation até o próximo objeto do arquivo
        int a = arq.IndexOf("  m_CharacterCreation:"); int z = a < 0 ? -1 : arq.IndexOf("\n--- !u!", a);
        string ini = a < 0 ? "" : (z < 0 ? arq.Substring(a) : arq.Substring(a, z - a));
        var nomes = System.Text.RegularExpressions.Regex.Matches(ini, @"^\s+fileName: (\S.*)$", System.Text.RegularExpressions.RegexOptions.Multiline);
        var versoes = System.Text.RegularExpressions.Regex.Matches(ini, @"^\s+- version: ([1-9]\d*)$", System.Text.RegularExpressions.RegexOptions.Multiline);
        R($"CRITÉRIO 5 (valores): {nomes.Count} nomes de arquivo preenchidos, {versoes.Count} versões maiores que 0; primeiro: {(nomes.Count > 0 ? nomes[0].Groups[1].Value : "-")}");
        string gui = File.ReadAllText(Path.Combine(Raiz, "client/Assets/Resources/guixdtdatas.asset"));
        R($"guixdtdatas: {System.Text.RegularExpressions.Regex.Matches(gui, @"^\s+- m_String:", System.Text.RegularExpressions.RegexOptions.Multiline).Count} entradas; {new FileInfo(Path.Combine(Raiz, "client/Assets/Resources/guixdtdatas.asset")).Length / 1024} KB (original 13,9 KB binário)");
        foreach (string f in Directory.GetFiles(Path.Combine(Raiz, "client", Pasta, "TableData.resourceFile"), "*.asset"))
            R($"tabela {Path.GetFileName(f)}: {new FileInfo(f).Length / 1024} KB");
    }

    // Shaders num bundle próprio (2026-11-19): antes cada bundle levava a sua cópia de cada shader (6.073 cópias, D1),
    // e corrigir um shader pedia refazer todos os bundles. Agora os outros bundles dependem do "shaders".
    internal const string BundleDeShaders = "shaders";
    internal const string ListaDeBundles = "bundles-lista.tsv";   // nome, asset, endereço: base da fase incremental "shaders"
    internal const string ListaDePermitidas = "bundles-permitidas.tsv";   // bundle, dependência permitida (portão do original)

    static AssetBundleBuild ShadersDoProjeto() => new AssetBundleBuild
    {
        assetBundleName = BundleDeShaders,
        assetNames = AssetDatabase.FindAssets("t:Shader", new[] { "Assets/ShadersOriginais" })
            .Select(AssetDatabase.GUIDToAssetPath).Where(a => a.EndsWith(".shader")).OrderBy(a => a, StringComparer.Ordinal).ToArray()
    };

    // Fase "shaders": refaz os bundles na mesma pasta, sem converter de novo e sem apagar a pasta. O build incremental
    // do Unity reescreve só os bundles que mudaram, e o manifesto (hashes que o WWWCached usa) sai certo.
    internal static void GeraBundlesIncremental()
    {
        string pasta = Path.Combine(Saida, "bundles");
        string lista = Path.Combine(pasta, ListaDeBundles);
        if (!File.Exists(lista)) throw new Exception($"sem {lista}: rode a fase bundles uma vez antes");
        var builds = File.ReadAllLines(lista).Select(l => l.Split('\t')).Where(p => p.Length == 3 && p[0] != BundleDeShaders)
            .GroupBy(p => p[0]).Select(g => new AssetBundleBuild
            {
                assetBundleName = g.Key,
                assetNames = g.Select(p => p[1]).ToArray(),
                addressableNames = g.All(p => p[2] == "") ? null : g.Select(p => p[2] == "" ? p[1] : p[2]).ToArray()
            }).ToList();
        builds.Add(ShadersDoProjeto());
        string perm = Path.Combine(pasta, ListaDePermitidas);
        if (!File.Exists(perm))
        {
            string env = Environment.GetEnvironmentVariable("FF_BUNDLES");
            CalculaPermitidas(string.IsNullOrEmpty(env) ? Padrao : env.Split(',').Select(b => b.Trim()).ToArray());
            R($"permitidas calculadas do original ({Permitidas.Count} bundles): {perm} não existia");
        }
        else Permitidas = File.ReadAllLines(perm).Select(l => l.Split('\t')).Where(p => p.Length == 2)
            .GroupBy(p => p[0]).ToDictionary(g => g.Key, g => new HashSet<string>(g.Select(p => p[1]).Where(d => d != "")));
        var t0 = DateTime.Now;
        var m = BuildPipeline.BuildAssetBundles(pasta, builds.ToArray(), BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.WebGL);
        if (m == null) throw new Exception("BuildAssetBundles falhou");
        R($"incremental: {builds.Count} bundles na lista; BuildAssetBundles em {(DateTime.Now - t0).TotalSeconds:0} s");
        RelataBundles(pasta, m);
    }

    internal static void GeraBundles(List<Entrada> entradas)
    {
        string pasta = Path.Combine(Saida, "bundles");
        if (Directory.Exists(pasta)) Directory.Delete(pasta, true);
        Directory.CreateDirectory(pasta);
        var builds = new List<AssetBundleBuild>();
        foreach (var g in entradas.Where(e => e.Falha == null && e.Arquivo != null).GroupBy(e => e.Bundle))
        {
            var unicas = g.GroupBy(e => e.Arquivo).Select(x => x.First()).ToList();
            builds.Add(new AssetBundleBuild { assetBundleName = g.Key.ToLowerInvariant(), assetNames = unicas.Select(e => e.Arquivo).ToArray(), addressableNames = unicas.Select(e => e.Caminho).ToArray() });
        }
        // Tiles como bundles de cena (D3): cena Map_XX_YY com o prefab convertido do tile.
        string envT = Environment.GetEnvironmentVariable("FF_TILES");
        string[] tiles = string.IsNullOrEmpty(envT) ? TilesPadrao : envT.Split(',').Select(t => t.Trim()).ToArray();
        var doMundo = new HashSet<string>();
        Directory.CreateDirectory(Path.Combine(Raiz, "client/Assets/Convertido/Cenas"));
        foreach (string tile in tiles)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Convertido/{tile}.prefab");
            if (prefab == null) { R($"tile {tile}: sem prefab convertido"); continue; }
            var cena = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.name = tile;
            string caminhoCena = $"Assets/Convertido/Cenas/{tile}.unity";
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(cena, caminhoCena);
            builds.Add(new AssetBundleBuild { assetBundleName = tile.ToLowerInvariant() + ".unity3d", assetNames = new[] { caminhoCena } });
            foreach (string dep in AssetDatabase.GetDependencies(caminhoCena, true))
                if (dep.EndsWith(".asset") && dep.StartsWith("Assets/Convertido/") && !dep.StartsWith(Pasta + "/")) doMundo.Add(dep);
        }
        // as partes de um mesmo arquivo de origem formam um bundle só
        string SemParte(string arq) => System.Text.RegularExpressions.Regex.Replace(Path.GetFileNameWithoutExtension(arq), "__p\\d+$", "").ToLowerInvariant();
        foreach (var g in doMundo.GroupBy(SemParte))
            builds.Add(new AssetBundleBuild { assetBundleName = "mundo/" + g.Key, assetNames = g.OrderBy(x => x, StringComparer.Ordinal).ToArray() });
        R($"tiles como cena: {tiles.Length}; contêineres do mundo usados: {doMundo.Count}");
        foreach (var g in Directory.GetFiles(Path.Combine(Raiz, "client", Pasta, "rec"), "*.asset").GroupBy(SemParte))
            builds.Add(new AssetBundleBuild { assetBundleName = "rec/" + g.Key, assetNames = g.Select(c => $"{Pasta}/rec/{Path.GetFileName(c)}").OrderBy(x => x, StringComparer.Ordinal).ToArray() });
        builds.Add(ShadersDoProjeto());
        File.WriteAllLines(Path.Combine(pasta, ListaDeBundles), builds.SelectMany(b => b.assetNames.Select((a, i) =>
            $"{b.assetBundleName}\t{a}\t{(b.addressableNames != null ? b.addressableNames[i] : "")}")));
        File.WriteAllLines(Path.Combine(pasta, ListaDePermitidas), Permitidas.OrderBy(k => k.Key, StringComparer.Ordinal)
            .SelectMany(k => k.Value.Count == 0 ? new[] { $"{k.Key}\t" } : k.Value.OrderBy(d => d, StringComparer.Ordinal).Select(d => $"{k.Key}\t{d}")));
        var m = BuildPipeline.BuildAssetBundles(pasta, builds.ToArray(), BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.WebGL);
        if (m == null) throw new Exception("BuildAssetBundles falhou");
        RelataBundles(pasta, m);
    }

    static void RelataBundles(string pasta, AssetBundleManifest m)
    {
        foreach (string b in m.GetAllAssetBundles().Where(b => !b.StartsWith("rec/") && !b.StartsWith("mundo/")))
            R($"bundle {b}: {new FileInfo(Path.Combine(pasta, b)).Length / 1024} KB; dependências: {string.Join(", ", m.GetAllDependencies(b))}");
        // Portão: um resourceFile convertido só depende (direto ou pelo rec/) dos resourceFiles de que o original dependia.
        DependenciasForaDoOriginal = 0;
        foreach (string b in m.GetAllAssetBundles().Where(b => b.EndsWith(".resourcefile")))
        {
            Permitidas.TryGetValue(b, out var ok);
            var fora = m.GetAllDependencies(b).Where(d => d.EndsWith(".resourcefile") && (ok == null || !ok.Contains(d))).ToList();
            long mb = (m.GetAllDependencies(b).Append(b).Sum(d => new FileInfo(Path.Combine(pasta, d)).Length)) / 1048576;
            if (fora.Count > 0) { DependenciasForaDoOriginal += fora.Count; R($"DEPENDÊNCIA FORA DO ORIGINAL: {b} → {string.Join(", ", fora)}"); }
            R($"fecho {b}: {m.GetAllDependencies(b).Length} bundles, {mb} MB");
        }
        R($"dependências fora do original: {DependenciasForaDoOriginal}");
        long total = Directory.GetFiles(pasta, "*", SearchOption.AllDirectories).Where(f => !f.EndsWith(".manifest")).Sum(f => new FileInfo(f).Length);
        R($"bundles: {m.GetAllAssetBundles().Length}; total {total / 1048576} MB");
    }

    // U09: a página escala o canvas para caber na janela, com a proporção do próprio canvas (faixas pretas
    // nas sobras), sem rodapé e sem multiplicar pela densidade da tela (B01, B03, B05, C08).
    static string Troca(string pagina, string de, string para)
    {
        if (!pagina.Contains(de)) throw new Exception("modelo da página mudou; não achei: " + de);
        return pagina.Replace(de, para);
    }

    static string AjustaPagina(string pagina)
    {
        pagina = Troca(pagina, "width=1020 height=638", "width=1020 height=638");
        pagina = Troca(pagina, "canvas.style.width = \"1020px\";", "ffAjusta();");
        pagina = Troca(pagina, "canvas.style.height = \"638px\";", "");
        pagina = Troca(pagina, "createUnityInstance(canvas, config,",
            "config.matchWebGLToCanvasSize = false; config.devicePixelRatio = 1; config.autoSyncPersistentDataPath = true;\n        createUnityInstance(canvas, config,");
        pagina = Troca(pagina, "</head>",
            "<style>html,body{margin:0;height:100%;background:#000;overflow:hidden}" +
            "#unity-container.unity-desktop{position:fixed;left:0;top:0;right:0;bottom:0;transform:none;display:flex;align-items:center;justify-content:center}" +
            "#unity-footer{display:none}</style>\n" +
            "<script>function ffAjusta(){var c=document.querySelector('#unity-canvas');if(!c)return;var w=c.width||1020,h=c.height||638;" +
            "var s=Math.min(innerWidth/w,innerHeight/h);c.style.width=Math.floor(w*s)+'px';c.style.height=Math.floor(h*s)+'px';}" +
            "addEventListener('resize',ffAjusta);setInterval(ffAjusta,500);" +
            // Screen.lockCursor do original: o navegador recusa a trava fora de um gesto do usuário; a recusa vira log, não alerta fatal
            "(function(){var p=Element.prototype.requestPointerLock;if(!p)return;Element.prototype.requestPointerLock=function(){try{var r=p.apply(this,arguments);" +
            "if(r&&r.catch)r.catch(function(e){console.warn('[pagina] trava do ponteiro recusada: '+e.name);});return r;}catch(e){console.warn('[pagina] trava do ponteiro recusada: '+e.name);}};})();</script>\n</head>");
        return pagina;
    }

    static string Limpo(string s, string permitidos) => new string(s.Select(c => char.IsLetterOrDigit(c) || permitidos.IndexOf(c) >= 0 ? c : '_').ToArray());

    // A30: pasta = caminho original (com "_" no fim, para a pasta não terminar em extensão); arquivo = nome original.
    internal static string ArquivoDaTextura(string bundle, string caminho, string nomeOriginal) =>
        $"{Pasta}/{bundle}/{Limpo(caminho, " _-./")}_/{Limpo(string.IsNullOrEmpty(nomeOriginal) ? "textura" : nomeOriginal, " _-.")}.asset";

    internal static void Compila()
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.runInBackground = true;   // C1 (2026-11-19): igual ao original (runInBackground 1 no mainData)
        PlayerSettings.WebGL.decompressionFallback = false;
        PlayerSettings.defaultWebScreenWidth = 1020; PlayerSettings.defaultWebScreenHeight = 638;   // B02: tamanho Web do original (PlayerSettings do mainData)
        // FF_DEV=1: build de desenvolvimento com símbolos embutidos (nomes de função na pilha de erro).
        bool dev = Environment.GetEnvironmentVariable("FF_DEV") == "1";
        PlayerSettings.WebGL.debugSymbolMode = dev ? WebGLDebugSymbolMode.Embedded : WebGLDebugSymbolMode.Off;
        // Com "ExplicitlyThrownExceptionsOnly", uma NullReferenceException derruba o jogo no WebGL
        // (docs/RISCOS-DO-PORTE.md, seção 4). O código de 2009 conta com exceções capturáveis.
        PlayerSettings.WebGL.exceptionSupport = dev ? WebGLExceptionSupport.FullWithStacktrace : WebGLExceptionSupport.FullWithoutStacktrace;
        PlayerSettings.SetStackTraceLogType(LogType.Exception, dev ? StackTraceLogType.Full : StackTraceLogType.ScriptOnly);
        // Log e aviso sem pilha: a pilha de milhares de avisos custava ~50 s de CPU no login (perfil da travada)
        PlayerSettings.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
        PlayerSettings.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
        PlayerSettings.SetStackTraceLogType(LogType.Error, dev ? StackTraceLogType.Full : StackTraceLogType.ScriptOnly);
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Convertido/Inicio.unity" }, locationPathName = Saida, target = BuildTarget.WebGL,
            assetBundleManifestPath = Path.Combine(Saida, "bundles/bundles.manifest"),
            options = dev ? BuildOptions.Development : BuildOptions.None,
        });
        R($"build {(dev ? "de desenvolvimento" : "final")}");
        R($"build do Inicio: {r.summary.result}; {r.summary.totalSize / 1048576} MB; erros {r.summary.totalErrors}");
        if (r.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new Exception("build falhou");
        // Arquivos da página (D5). O transporte soma 100 à porta: 23100 vira o WebSocket 23200.
        File.WriteAllText(Path.Combine(Saida, "loginInfo.php"), "127.0.0.1:23100");
        File.WriteAllText(Path.Combine(Saida, "assetInfo.php"), "bundles/");
        File.WriteAllText(Path.Combine(Saida, "rankurl.txt"), "rank/");
        File.WriteAllText(Path.Combine(Saida, "local.php"), "Local:0");   // localized.SetLocalState
        // Funções da página que o jogo chama por Application.ExternalCall; aqui só registram a chamada.
        string html = Path.Combine(Saida, "index.html");
        string stubs = "<script>['MarkProgress','authDoCallback','HomePage','PageOut','PayPage','downloadTrackingStarted']" +
            ".forEach(function(n){window[n]=function(){console.log('[pagina] '+n,[].slice.call(arguments).join(','));};});</script>";
        string pagina = File.ReadAllText(html).Replace("<body>", "<body>\n    " + stubs + "\n    <script src=\"autologin.js\"></script>");
        // a instância do Unity fica acessível para o login automático da página
        pagina = pagina.Replace(".then((unityInstance) => {", ".then((unityInstance) => { window.ffUnity = unityInstance;");
        pagina = AjustaPagina(pagina);
        File.WriteAllText(html, pagina);
        // Login automático (?auto=1), só para teste local: usa o login web do site original
        // (GlobalManager.SetTEGid/SetAuthid/DoAuth) e o Play da seleção. Credencial de teste em
        // ~/.credentials/fusionfall-teste.env (regra 9); o arquivo gerado fica em derived/, fora do git.
        string cred = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".credentials/fusionfall-teste.env");
        if (File.Exists(cred))
        {
            var kv = File.ReadAllLines(cred).Where(l => l.Contains("=")).ToDictionary(l => l.Substring(0, l.IndexOf('=')), l => l.Substring(l.IndexOf('=') + 1));
            File.WriteAllText(Path.Combine(Saida, "autologin.json"), $"{{\"login\":\"{kv["FF_LOGIN"]}\",\"senha\":\"{kv["FF_SENHA"]}\"}}");
        }
        File.Copy(Path.Combine(Raiz, "client/Assets/Editor/Fase1/autologin.js.txt"), Path.Combine(Saida, "autologin.js"), true);
    }
}

// Importação das texturas convertidas: sem arredondar para potência de 2, com os ajustes do original.
public class ConversorDeBundlesImportacao : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!ConversorDeBundles.ajustes.TryGetValue(assetPath, out Texture25 t)) return;
        var ti = (TextureImporter)assetImporter;
        ti.npotScale = TextureImporterNPOTScale.None;
        ti.mipmapEnabled = t.MipMap;
        ti.wrapMode = t.WrapMode == 1 ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
        ti.filterMode = (FilterMode)Mathf.Clamp(t.FilterMode, 0, 2);
        ti.alphaIsTransparency = false;
        ti.maxTextureSize = 4096;
        ti.isReadable = false;
    }
}
