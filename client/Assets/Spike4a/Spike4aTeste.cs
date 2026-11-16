// Spike do passo 4a (tests/bench/2026-11-16-f1-4a-spike/cenario.md): carrega um bundle convertido
// pela mesma API que o código original usa (WWWCached, Contains, Load) e mede cada critério.
using System.Collections;
using System.Threading;
using UnityEngine;

public class Spike4aTeste : MonoBehaviour
{
    const string Bundle = "CharacterCreation.resourceFile";
    const int Versao = 1;
    // Caminhos em caixa mista, como o código original pede (os do m_Container são minúsculos).
    const string CaminhoFundo = "CharacterCreationAssets/login_screen_bg_16x10.png";
    const string CaminhoSom = "CC Sound/beeping.wav";
    const string CaminhoModelo = "Mob/npc_computress.kfm";

    Texture2D fundo;
    int excecoes;

    void Awake()
    {
        Application.logMessageReceived += (msg, pilha, tipo) => { if (tipo == LogType.Exception || tipo == LogType.Error) excecoes++; };
        float t0 = Time.realtimeSinceStartup;
        var relogio = System.Diagnostics.Stopwatch.StartNew();
        Thread.Sleep(1000);
        Log($"c9 Thread.Sleep(1000) levou {Time.realtimeSinceStartup - t0:0.000} s (Stopwatch {relogio.ElapsedMilliseconds} ms)");
    }

    IEnumerator Start()
    {
        string pagina = Application.absoluteURL;
        int q = pagina.IndexOf('?'); if (q >= 0) pagina = pagina.Substring(0, q);
        string url = pagina.Substring(0, pagina.LastIndexOf('/') + 1) + "bundles/" + Bundle;
        Log($"c10 sem a classe Caching no WebGL: o cache se mede na aba de rede ({url})");

        var w = new WWWCached(url, Versao);
        while (!w.isDone) yield return null;
        AssetBundle b = w.assetBundle;
        Log($"c3 bundle: {(b ? "carregado" : "FALHOU: " + w.error)}");
        if (!b) yield break;

        Log($"c4 Contains(\"{CaminhoFundo}\") = {b.Contains(CaminhoFundo)}");
        fundo = b.Load(CaminhoFundo, typeof(Texture2D)) as Texture2D;
        Log($"c5 textura: {(fundo ? $"{fundo.width}x{fundo.height}" : "nula")} (original 1020x638)");

        var som = b.Load(CaminhoSom, typeof(AudioClip)) as AudioClip;
        if (som) { som.LoadAudioData(); while (som.loadState == AudioDataLoadState.Loading) yield return null; }
        Log($"c6 som: {(som ? $"{som.length:0.000} s, {som.loadState}" : "nulo")} (original 1,200 s)");
        if (som) gameObject.AddComponent<AudioSource>().PlayOneShot(som);

        // como o original (cnDexterShipEventScene.cs:1216): pede Transform e instancia sem ativar nada
        var modelo = b.Load(CaminhoModelo, typeof(Transform)) as Transform;
        Log($"c7 Load(\"{CaminhoModelo}\", typeof(Transform)): {(modelo ? "Transform da raiz '" + modelo.name + "'" : "nulo")}");
        if (modelo)
        {
            GameObject go = ((Transform)Instantiate((Object)modelo)).gameObject;
            int rs = 0, comTextura = 0;
            Bounds caixa = default; bool primeira = true;
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
            {
                rs++;
                if (r.sharedMaterial && r.sharedMaterial.mainTexture) comTextura++;
                if (primeira) { caixa = r.bounds; primeira = false; } else caixa.Encapsulate(r.bounds);
                Material mt = r.sharedMaterial;
                Log($"c8 diag: {r.GetType().Name} '{r.name}' ativo {r.gameObject.activeInHierarchy} ligado {r.enabled} limites {r.bounds.center} {r.bounds.size} shader '{(mt ? mt.shader.name : "-")}' suportado {(mt ? mt.shader.isSupported : false)} textura {(mt && mt.mainTexture ? mt.mainTexture.width + "x" + mt.mainTexture.height : "-")}");
            }
            Log($"c7 modelo: {rs} renderizadores, {comTextura} com material e textura; {go.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length} com ossos");
            foreach (Animation an in go.GetComponentsInChildren<Animation>(true))
            {
                Log($"c8 animação: {an.GetClipCount()} clipes, padrão '{(an.clip ? an.clip.name : "-")}'");
                if (an.clip) an.Play();
            }
            Camera cam = Camera.main;
            cam.rect = new Rect(0.5f, 0f, 0.5f, 1f);
            float raio = Mathf.Max(caixa.extents.magnitude, 0.5f);
            cam.transform.position = caixa.center + new Vector3(0f, raio * 0.2f, raio * 2.5f);
            cam.transform.LookAt(caixa.center);
            cam.nearClipPlane = raio * 0.05f; cam.farClipPlane = raio * 20f;
            Log($"c8 diag: raiz ativa {go.activeInHierarchy}; câmera em {cam.transform.position} olhando {caixa.center}, raio {raio:0.00}");
        }
        else Log("c7 modelo: nulo");

        yield return new WaitForSeconds(1f);
        Log($"c11 exceções e erros no console: {excecoes}");
        Log("FIM");
    }

    void OnGUI()
    {
        if (fundo) GUI.DrawTexture(new Rect(0, 0, Screen.width / 2f, Screen.height), fundo, ScaleMode.ScaleToFit);
    }

    static void Log(string s) => Debug.Log("[SPIKE] " + s);
}
