// Camada de compatibilidade: APIs do Unity 2.5 (build do FusionFall) sobre o Unity 6.
// Regra: o que dá para resolver aqui fica aqui. O que exige mexer no código
// original vira uma troca em tools/compat/trocas.py, conferida por contagem.
// Itens marcados "APROXIMAÇÃO" precisam de gabarito antes de valerem como fiéis.
using System;
using System.Collections.Generic;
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
public class WWWCached : IDisposable
{
    readonly UnityWebRequest req;
    readonly UnityWebRequestAsyncOperation op;
    public bool useLowPriorityDecompression;

    public WWWCached(string url, int version)
    {
        req = UnityWebRequestAssetBundle.GetAssetBundle(url, (uint)Math.Max(0, version), 0);
        op = req.SendWebRequest();
    }

    public bool isDone => op.isDone;
    public bool isDownloading => !op.isDone;
    public float progress => req.downloadProgress;
    public string error => string.IsNullOrEmpty(req.error) ? null : req.error;
    public AssetBundle assetBundle =>
        op.isDone && req.result == UnityWebRequest.Result.Success ? DownloadHandlerAssetBundle.GetContent(req) : null;

    public void Dispose() => req.Dispose();
}

// Partículas legadas, removidas no Unity 2018.3. Os campos seguem os nomes
// serializados nos assets (m_WidthCurve, m_HeightCurve, UV Animation...).
// O comportamento entra na Fase 2, na conversão para ParticleSystem.
public class ParticleEmitter : MonoBehaviour
{
    public bool emit = true;
    public float minSize, maxSize, minEnergy, maxEnergy, minEmission, maxEmission;
    public Vector3 worldVelocity, localVelocity, rndVelocity;
    public bool useWorldSpace;
    public int particleCount;

    public void Emit() { }
    public void Emit(int count) { }
    public void Emit(Vector3 pos, Vector3 velocity, float size, float energy, Color color) { }
    public void ClearParticles() { }
}

public class ParticleAnimator : MonoBehaviour
{
    public bool doesAnimateColor, autodestruct;
    public Color[] colorAnimation = new Color[5];
    public Vector3 worldRotationAxis, localRotationAxis, rndForce, force;
    public float sizeGrow, damping;
}

public class ParticleRenderer : MonoBehaviour
{
    public AnimationCurve widthCurve = new AnimationCurve();
    public AnimationCurve heightCurve = new AnimationCurve();
    public AnimationCurve rotationCurve = new AnimationCurve();
    public Rect[] uvTiles = new Rect[0];
    public int uvAnimationXTile = 1, uvAnimationYTile = 1;
    public float uvAnimationCycles = 1f;
    public float lengthScale, velocityScale, cameraVelocityScale, maxParticleSize = 0.25f;
    public Material[] materials = new Material[0];
}

// MovieTexture saiu no Unity 2019. Nos assets não há vídeo; o cnMoviePlayer também
// baixa vídeo por URL. Sem fonte de vídeo provada, esta classe só mantém o código
// compilando: não toca nada e informa "pronto" para o jogo seguir.
// Como o código do jogo está no namespace global, esta classe tem prioridade sobre
// a UnityEngine.MovieTexture obsoleta.
public class MovieTexture : ScriptableObject
{
    public AudioClip audioClip;
    public bool isPlaying { get; private set; }
    public bool isReadyToPlay => true;
    public bool loop;
    public void Play() { isPlaying = false; }
    public void Stop() { isPlaying = false; }
    public void Pause() { isPlaying = false; }
    public static implicit operator Texture(MovieTexture m) => null;
}

// GUITexture saiu no Unity 2019. Guarda os campos para o código compilar; o desenho
// na tela entra na camada de interface da Fase 1.
public class GUITexture : MonoBehaviour
{
    public Texture texture;
    public Color color = Color.gray;
    public Rect pixelInset;
    public RectOffset border = new RectOffset();
    public bool HitTest(Vector3 posicaoTela) => false;
    public Rect GetScreenRect() => pixelInset;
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
    public static AssetBundleRequest LoadAsynchronous(this AssetBundle b, string nome, Type tipo, int prioridade)
    {
        AssetBundleRequest r = b.LoadAssetAsync(nome, tipo);
        r.priority = prioridade;
        return r;
    }

    // Unity 2.5: AssetBundle.Load(nome, tipo).
    public static UnityEngine.Object Load(this AssetBundle b, string nome, Type tipo) => b.LoadAsset(nome, tipo);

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
