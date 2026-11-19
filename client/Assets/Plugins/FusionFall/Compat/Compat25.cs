// Camada de compatibilidade: APIs do Unity 2.5 (build do FusionFall) sobre o Unity 6.
// Regra: o que dá para resolver aqui fica aqui. O que exige mexer no código
// original vira uma troca em tools/compat/trocas.py, conferida por contagem.
// Itens marcados "APROXIMAÇÃO" precisam de gabarito antes de valerem como fiéis.
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

// No Unity 2.5, AsyncOperation se chamava AsynchronousOperation.
// A conversão implícita cobre os casts do código original: (AsynchronousOperation)request.
public class AsynchronousOperation
{
    public readonly AsyncOperation op;

    public AsynchronousOperation(AsyncOperation op) { this.op = op; }

    public bool isDone => op == null || op.isDone;
    public float progress => op == null ? 1f : op.progress;
    public int priority
    {
        get => op == null ? 0 : op.priority;
        set { if (op != null) op.priority = value; }
    }

    public static implicit operator AsynchronousOperation(AsyncOperation op) => op == null ? null : new AsynchronousOperation(op);
}

// Download de bundle com cache por versão (API própria do Unity do FusionFall).
// No navegador o cache é o do Unity Web. A origem dos bundles (convertidos ou
// originais lidos em execução) se decide no S5; esta classe só carrega bundles do Unity 6.
// Decisão D2 (docs/MAPA-DO-CLIENTE.md): o código original não carrega dependências, porque os
// bundles do Unity 2.5 eram autossuficientes. Os bundles convertidos compartilham recursos; por
// isso o WWWCached lê o AssetBundleManifest (arquivo "bundles" na mesma pasta) e baixa as
// dependências antes de entregar o bundle pedido. Sem o manifesto, segue sem dependências.
public class WWWCached : IDisposable
{
    public const string NomeDoManifesto = "bundles";
    static readonly Dictionary<string, AssetBundleManifest> manifestos = new Dictionary<string, AssetBundleManifest>();
    static readonly Dictionary<string, UnityWebRequest> pedidosDoManifesto = new Dictionary<string, UnityWebRequest>();
    // Um pedido por arquivo de bundle: o mesmo bundle pode chegar como dependência e depois como pedido principal.
    static readonly Dictionary<string, UnityWebRequest> pedidos = new Dictionary<string, UnityWebRequest>();

    readonly string pasta, nome;
    readonly uint versao;
    UnityWebRequest req;
    List<UnityWebRequest> minhasDependencias;
    public bool useLowPriorityDecompression;

    // O build do Unity grava os bundles em minúsculas; o código original pede o nome com maiúsculas
    // (ex.: CharacterCreation.resourceFile). O arquivo pedido ao servidor é sempre o nome em minúsculas.
    public WWWCached(string url, int version)
    {
        versao = (uint)Math.Max(0, version);
        int barra = url.LastIndexOf('/');
        pasta = barra < 0 ? "" : url.Substring(0, barra + 1);
        nome = (barra < 0 ? url : url.Substring(barra + 1)).ToLowerInvariant();
        if (!pedidosDoManifesto.ContainsKey(pasta))
        {
            var m = UnityWebRequestAssetBundle.GetAssetBundle(pasta + NomeDoManifesto);
            m.SendWebRequest();
            pedidosDoManifesto[pasta] = m;
        }
        Avanca();
    }

    static UnityWebRequest Pede(string url, Func<UnityWebRequest> cria)
    {
        // um pedido que falhou é refeito: o AssetLoader original tenta de novo até 20 vezes
        if (!pedidos.TryGetValue(url, out UnityWebRequest r) || (r.isDone && r.result != UnityWebRequest.Result.Success))
        { r = cria(); r.SendWebRequest(); pedidos[url] = r; }
        return r;
    }

    static AssetBundle Conteudo(UnityWebRequest r) =>
        r.result == UnityWebRequest.Result.Success ? ((DownloadHandlerAssetBundle)r.downloadHandler).assetBundle : null;

    // Avança as etapas sem corrotina: manifesto → dependências → bundle pedido.
    bool Avanca()
    {
        if (req != null) return req.isDone;
        if (minhasDependencias == null)
        {
            UnityWebRequest m = pedidosDoManifesto[pasta];
            if (!m.isDone) return false;
            if (!manifestos.ContainsKey(pasta))
            {
                AssetBundle mb = Conteudo(m);
                manifestos[pasta] = mb ? mb.LoadAsset<AssetBundleManifest>("AssetBundleManifest") : null;
            }
            minhasDependencias = new List<UnityWebRequest>();
            AssetBundleManifest man = manifestos[pasta];
            if (man != null)
                foreach (string dep in man.GetAllDependencies(nome))
                {
                    if (dep == nome) continue;
                    Hash128 h = man.GetAssetBundleHash(dep);
                    minhasDependencias.Add(Pede(pasta + dep, () => UnityWebRequestAssetBundle.GetAssetBundle(pasta + dep, h, 0)));
                }
        }
        foreach (UnityWebRequest d in minhasDependencias) if (!d.isDone) return false;
        foreach (UnityWebRequest d in minhasDependencias) Conteudo(d);
        req = Pede(pasta + nome, () => UnityWebRequestAssetBundle.GetAssetBundle(pasta + nome, versao, 0));
        return false;
    }

    public bool isDone => Avanca();
    public bool isDownloading => !isDone;
    public float progress => req == null ? 0f : req.downloadProgress;
    public string error => req == null || string.IsNullOrEmpty(req.error) ? null : req.error;
    public AssetBundle assetBundle => isDone ? Conteudo(req) : null;

    // O pedido fica no cache estático: outro WWWCached pode reaproveitar o mesmo bundle.
    public void Dispose() { }
}

// Unity 2.5: AssetBundle.LoadAsynchronous devolvia um pedido que o código original trata como
// pronto na hora (AssetLoader.Load síncrono confere isDone logo depois de pedir). Este invólucro
// termina a carga na criação e, se o tipo pedido é componente, devolve o componente da raiz.
// APROXIMAÇÃO: a carga deixa de ser assíncrona; medir travadas antes de valer como fiel.
public class PedidoDeAsset
{
    public readonly AssetBundleRequest pedido;
    public readonly UnityEngine.Object asset;
    public int priority { get; set; }

    public PedidoDeAsset(AssetBundle b, string nome, Type tipo)
    {
        bool componente = tipo != null && typeof(Component).IsAssignableFrom(tipo);
        pedido = b.LoadAssetAsync(nome, componente ? typeof(GameObject) : tipo);
        UnityEngine.Object o = pedido.asset;   // acessar asset termina a carga agora
        asset = componente ? (o is GameObject g ? g.GetComponent(tipo) : null) : o;
    }

    public bool isDone => true;
    public float progress => 1f;
    public UnityEngine.Object[] allAssets => asset ? new[] { asset } : new UnityEngine.Object[0];
    public static implicit operator AsynchronousOperation(PedidoDeAsset p) => p == null ? null : new AsynchronousOperation(p.pedido);
}

public static class Compat25Extensoes
{
    // Material.SetTexturePivot (API do Unity do FusionFall, usada no minimapa).
    // Guarda o pivô num vetor do material; o shader do minimapa usa na Fase 1.
    public static void SetTexturePivot(this Material m, string propriedade, Vector2 pivo)
    {
        if (m != null) m.SetVector(propriedade + "_Pivot", new Vector4(pivo.x, pivo.y, 0f, 0f));
    }

    // Unity 2.5: AssetBundle.LoadAsynchronous(nome, tipo, prioridade).
    public static PedidoDeAsset LoadAsynchronous(this AssetBundle b, string nome, Type tipo, int prioridade) =>
        new PedidoDeAsset(b, nome, tipo) { priority = prioridade };

    // Unity 2.5: AssetBundle.Load(nome, tipo).
    // No Unity 2.5, pedir um tipo de componente (ex.: typeof(Transform)) devolvia o componente da
    // raiz do prefab. No Unity 6, LoadAsset com tipo de componente devolve nulo (spike 4a, rodada 3).
    public static UnityEngine.Object Load(this AssetBundle b, string nome, Type tipo)
    {
        if (tipo != null && typeof(Component).IsAssignableFrom(tipo))
        {
            var go = b.LoadAsset(nome, typeof(GameObject)) as GameObject;
            return go ? go.GetComponent(tipo) : null;
        }
        return b.LoadAsset(nome, tipo);
    }

    // API do Unity do FusionFall: malha da região [x, x+w) × [y, y+h) do heightmap,
    // em coordenadas locais do terreno. APROXIMAÇÃO: conferir no S5 contra o original.
    public static void GetSubMesh(this TerrainData td, int x, int y, int w, int h, Mesh mesh)
    {
        int res = td.heightmapResolution;
        x = Mathf.Clamp(x, 0, res - 1); y = Mathf.Clamp(y, 0, res - 1);
        w = Mathf.Clamp(w, 1, res - x); h = Mathf.Clamp(h, 1, res - y);
        float[,] alturas = td.GetHeights(x, y, w, h);
        Vector3 passo = new Vector3(td.size.x / (res - 1), td.size.y, td.size.z / (res - 1));
        var vertices = new Vector3[w * h];
        var uvs = new Vector2[w * h];
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                vertices[j * w + i] = new Vector3((x + i) * passo.x, alturas[j, i] * passo.y, (y + j) * passo.z);
                uvs[j * w + i] = new Vector2((x + i) / (float)(res - 1), (y + j) / (float)(res - 1));
            }
        var tri = new List<int>((w - 1) * (h - 1) * 6);
        for (int j = 0; j < h - 1; j++)
            for (int i = 0; i < w - 1; i++)
            {
                int a = j * w + i, b = a + 1, c = a + w, d = c + 1;
                tri.AddRange(new[] { a, c, b, b, c, d });
            }
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.SetTriangles(tri, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}

// Valor de apoio para variáveis "ref" que o decompilador declarou sem valor inicial
// (o C# exige um). O código reatribui a referência antes de usar.
public static class RefVazio<T>
{
    public static T Valor;
}

public static class Compat25
{
    // PlayerPrefs (2026-11-19, E1/F1): o código do jogo nunca chama Save. O web player 2.5 gravava ao sair;
    // no WebGL a aba fecha sem esse passo. Gravar a cada mudança preserva o efeito do original.
    public static void PrefsSetInt(string k, int v) { PlayerPrefs.SetInt(k, v); PlayerPrefs.Save(); }
    public static void PrefsSetFloat(string k, float v) { PlayerPrefs.SetFloat(k, v); PlayerPrefs.Save(); }
    public static void PrefsSetString(string k, string v) { PlayerPrefs.SetString(k, v); PlayerPrefs.Save(); }
    // SystemInfo da máquina (2026-11-19, tests/bench/2026-11-19-distancia): o cnOption escolhe a qualidade gráfica
    // (e a distância de visão) pela máquina. O web player 2.5 informava a máquina real; no WebGL o Unity 6 informa 1 núcleo.
    // Núcleos: navigator.hardwareConcurrency. Memórias: o valor do Unity, sem mudança. Uma linha [sistema] no console.
    public static int ProcessorCount { get { Registra(); return nucleos; } }
    public static int GraphicsMemorySize { get { Registra(); return SystemInfo.graphicsMemorySize; } }
    public static int SystemMemorySize { get { Registra(); return memoria; } }
    static bool registrado;
    static int nucleos;
    static int memoria;
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern int FFSistema_Nucleos();
    [DllImport("__Internal")] static extern int FFSistema_MemoriaMB();
#else
    static int FFSistema_Nucleos() => SystemInfo.processorCount;
    static int FFSistema_MemoriaMB() => SystemInfo.systemMemorySize;
#endif
    static void Registra()
    {
        if (registrado) return;
        registrado = true;
        nucleos = Math.Max(SystemInfo.processorCount, FFSistema_Nucleos());
        // Memória: no WebGL o Unity informa o heap do wasm (medido: 251 MB). navigator.deviceMemory dá a memória da
        // máquina (com teto do navegador, 8 GB no Chrome); fica o maior dos dois (2026-11-19, tests/bench/2026-11-19-lote-zl).
        memoria = Math.Max(SystemInfo.systemMemorySize, FFSistema_MemoriaMB());
        Debug.Log($"[sistema] nucleos unity={SystemInfo.processorCount} entregue={nucleos} memoriaVideo={SystemInfo.graphicsMemorySize} memoria unity={SystemInfo.systemMemorySize} entregue={memoria} gpu={SystemInfo.graphicsDeviceName}");
    }
    // Thread.Sleep do Unity 2.5: prendia a thread principal pelo tempo pedido.
    // No WebGL, Thread.Sleep volta na hora (spike 4a); esta espera ocupada prende como o original.
    // Teto: se o relógio não anda em 10^8 voltas, para (evita laço infinito).
    public static void Dorme(int ms)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        var relogio = System.Diagnostics.Stopwatch.StartNew();
        long voltas = 0;
        while (relogio.ElapsedMilliseconds < ms)
            if (++voltas >= 100000000L && relogio.ElapsedMilliseconds == 0) break;
#else
        System.Threading.Thread.Sleep(ms);
#endif
    }

    // UnityEditor.AssetDatabase.LoadAssetAtPath no código original: só existe no editor.
    // No build do jogo devolve null, como no Web Player de 2010.
    public static UnityEngine.Object EditorLoadAssetAtPath(string caminho, Type tipo)
    {
#if UNITY_EDITOR
        return UnityEditor.AssetDatabase.LoadAssetAtPath(caminho, tipo);
#else
        return null;
#endif
    }

    // WWW.movie: sem fonte de vídeo provada (ver MovieTexture acima).
    public static MovieTexture MovieDeWWW(WWW www) => ScriptableObject.CreateInstance<MovieTexture>();

    // Lightmap de terreno do Unity 2.x (TerrainData.lightmap). O importador do S5 preenche.
    public static readonly Dictionary<TerrainData, Texture2D> LightmapsDeTerreno = new Dictionary<TerrainData, Texture2D>();

    public static Texture2D GetTerrainLightmap(TerrainData td) =>
        td != null && LightmapsDeTerreno.TryGetValue(td, out Texture2D t) ? t : null;

    // Application.PreloadAndGarbageCollect() do Unity do FusionFall.
    public static void PreloadAndGarbageCollect()
    {
        Resources.UnloadUnusedAssets();
        GC.Collect();
    }

    // Application.LoadLevelAdditiveAsynchronous(nível, prioridade, atrasoDoLateAwake).
    // O atraso do LateAwake não existe no Unity 6; fica registrado para a Fase 1.
    public static AsynchronousOperation LoadLevelAdditiveAsynchronous(string nivel, int prioridade, int atrasoLateAwake)
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(nivel, LoadSceneMode.Additive);
        if (op != null) op.priority = prioridade;
        return op;
    }

    // Resources.GarbageCollectAssets(limite).
    public static AsynchronousOperation GarbageCollectAssets(int limite) => Resources.UnloadUnusedAssets();

    // AudioSource.rolloffFactor (Unity 2.x). APROXIMAÇÃO: 0 = sem atenuação (som 2D);
    // acima de 0, atenuação logarítmica com distância mínima 1/fator. Conferir com gabarito de áudio.
    public static void SetRolloffFactor(AudioSource a, float fator)
    {
        if (a == null) return;
        if (fator <= 0f) { a.spatialBlend = 0f; return; }
        a.spatialBlend = 1f;
        a.rolloffMode = AudioRolloffMode.Logarithmic;
        a.minDistance = 1f / fator;
    }

    // AudioSource.maxVolume (Unity 2.x). APROXIMAÇÃO: vira o volume da fonte.
    public static void SetMaxVolume(AudioSource a, float volume)
    {
        if (a != null) a.volume = volume;
    }

    // UnityEngine.GUIClip ficou interno no Unity 6. APROXIMAÇÃO: converte do espaço
    // do clip atual para o da tela pela matriz da GUI. Conferir no minimapa e nas janelas.
    public static Rect GUIClipUnclip(Rect r)
    {
        Vector2 p = GUIUtility.GUIToScreenPoint(r.position);
        return new Rect(p.x, p.y, r.width, r.height);
    }

    // new Material(códigoShaderLab) não existe no Unity 6. Procura o shader pelo nome
    // declarado no código; sem ele, usa um shader interno. Os efeitos de tela viram
    // pós-processamento URP na Fase 3.
    public static Material MaterialFromSource(string codigo)
    {
        Match m = Regex.Match(codigo ?? "", "Shader\\s+\"([^\"]+)\"");
        Shader s = m.Success ? Shader.Find(m.Groups[1].Value) : null;
        if (s == null)
        {
            Debug.LogWarning("[Compat25] shader de código-fonte sem equivalente: " + (m.Success ? m.Groups[1].Value : "?"));
            s = Shader.Find("Hidden/Internal-Colored");
        }
        return new Material(s);
    }
}
