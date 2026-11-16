// Carrega os tiles do mundo convertidos (AssetBundles) em volta da câmera e descarrega os distantes.
// Um tile por vez, assíncrono; dependências pelo manifesto; contagem de referência por bundle.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class CarregadorDeTiles : MonoBehaviour
{
    [Serializable] public class Tile { public string tile, bundle; public float cx, cy, cz, sx, sy, sz; }
    [Serializable] class Lista { public Tile[] itens; }

    public string baseUrl = "Bundles/";
    public float raio = 1.1f;          // em tamanhos de tile: 1 = vizinhos diretos (3 × 3)
    public Transform alvo;
    public Tile[] tiles;
    public bool Pronto { get; private set; }
    public int Carregados => instancias.Count;
    public event Action<string, string> Aviso;   // (tipo, tile)
    public static bool SemTerreno;               // diagnóstico: ?semterreno=1 na URL

    AssetBundleManifest manifesto;
    readonly Dictionary<string, AssetBundle> bundles = new Dictionary<string, AssetBundle>();
    readonly Dictionary<string, int> refs = new Dictionary<string, int>();
    readonly Dictionary<string, GameObject> instancias = new Dictionary<string, GameObject>();
    readonly HashSet<string> carregando = new HashSet<string>();
    float tamTile = 512f;
    bool ocupado;

    IEnumerator Start()
    {
        using (var r = UnityWebRequest.Get(baseUrl + "indice-tiles.json"))
        {
            yield return r.SendWebRequest();
            tiles = JsonUtility.FromJson<Lista>("{\"itens\":" + r.downloadHandler.text + "}").itens;
        }
        tamTile = Mathf.Max(256f, tiles.Select(t => Mathf.Max(t.sx, t.sz)).OrderBy(v => v).ElementAt(tiles.Length / 2));
        using (var r = UnityWebRequestAssetBundle.GetAssetBundle(baseUrl + "bundles-webgl"))
        {
            yield return r.SendWebRequest();
            var b = DownloadHandlerAssetBundle.GetContent(r);
            manifesto = b.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
        }
        Pronto = true;
        Debug.Log($"[Mundo] índice com {tiles.Length} tiles; tamanho de tile {tamTile:0}");
    }

    void Update()
    {
        if (!Pronto || alvo == null) return;
        Vector3 p = alvo.position;
        float lim = raio * tamTile;
        var perto = tiles.Where(t => Mathf.Abs(t.cx - p.x) <= lim && Mathf.Abs(t.cz - p.z) <= lim)
                         .OrderBy(t => (new Vector2(t.cx - p.x, t.cz - p.z)).sqrMagnitude).ToList();
        foreach (string nome in instancias.Keys.ToList())
            if (!perto.Any(t => t.tile == nome)) Descarrega(nome);
        if (!ocupado)
        {
            var proximo = perto.FirstOrDefault(t => !instancias.ContainsKey(t.tile) && !carregando.Contains(t.tile));
            if (proximo != null) StartCoroutine(Carrega(proximo));
        }
    }

    IEnumerator Carrega(Tile t)
    {
        ocupado = true; carregando.Add(t.tile);
        float t0 = Time.realtimeSinceStartup;
        var lista = manifesto.GetAllDependencies(t.bundle).Concat(new[] { t.bundle }).ToList();
        foreach (string b in lista)
        {
            if (!bundles.ContainsKey(b))
            {
                using (var r = UnityWebRequestAssetBundle.GetAssetBundle(baseUrl + b))
                {
                    yield return r.SendWebRequest();
                    if (r.result != UnityWebRequest.Result.Success) { Debug.LogWarning("[Mundo] falhou " + b + ": " + r.error); continue; }
                    bundles[b] = DownloadHandlerAssetBundle.GetContent(r);
                }
            }
            refs[b] = (refs.TryGetValue(b, out int n) ? n : 0) + 1;
        }
        var pedido = bundles[t.bundle].LoadAssetAsync<GameObject>(t.tile);
        yield return pedido;
        var go = Instantiate((GameObject)pedido.asset);
        go.name = t.tile;
        if (SemTerreno) foreach (Terrain ter in go.GetComponentsInChildren<Terrain>(true)) ter.gameObject.SetActive(false);
        instancias[t.tile] = go;
        carregando.Remove(t.tile); ocupado = false;
        Debug.Log($"[Mundo] carregou {t.tile} em {(Time.realtimeSinceStartup - t0) * 1000f:0} ms ({lista.Count} bundles; ativos {instancias.Count})");
        Aviso?.Invoke("carregou", t.tile);
    }

    void Descarrega(string nome)
    {
        Destroy(instancias[nome]);
        instancias.Remove(nome);
        var t = tiles.First(x => x.tile == nome);
        foreach (string b in manifesto.GetAllDependencies(t.bundle).Concat(new[] { t.bundle }))
        {
            if (!refs.ContainsKey(b)) continue;
            if (--refs[b] <= 0) { refs.Remove(b); bundles[b].Unload(true); bundles.Remove(b); }
        }
        Debug.Log($"[Mundo] descarregou {nome} (ativos {instancias.Count}; bundles abertos {bundles.Count})");
        Aviso?.Invoke("descarregou", nome);
    }
}
